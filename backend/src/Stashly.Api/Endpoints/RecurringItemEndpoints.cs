using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Core;
using Stashly.Core.Entities;
using Stashly.Core.Services;
using Stashly.Infrastructure.Data;

namespace Stashly.Api.Endpoints;

public static class RecurringItemEndpoints
{
    private const int MaxNoteLength = 500;

    public static void MapRecurringItemEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/recurring-items").RequireAuthorization();

        group.MapGet("", async (string? month, Guid? categoryId, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var currentMonth = MonthKey.FromDate(DateOnly.FromDateTime(DateTime.UtcNow));
            var monthKey = currentMonth;
            if (month is not null && !MonthKey.TryParse(month, out monthKey))
                return Problem("Invalid month; expected yyyy-MM.");

            var userId = principal.GetUserId();
            var categories = await db.Categories.Where(c => c.UserId == userId).ToDictionaryAsync(c => c.Id);
            if (categoryId is not null && !categories.ContainsKey(categoryId.Value))
                return Problem("Unknown category.");

            var all = await db.RecurringRules.Where(r => r.UserId == userId).ToListAsync();
            var active = RecurringItemService.ActiveInMonth(all, monthKey, categoryId);

            var monthString = monthKey.ToString();
            var paidIds = (await db.RecurringItemPayments
                    .Where(p => p.Month == monthString && db.RecurringRules.Any(r => r.Id == p.RecurringRuleId && r.UserId == userId))
                    .Select(p => p.RecurringRuleId)
                    .ToListAsync())
                .ToHashSet();

            List<RecurringItemResponse> Section(RecurringKind kind) => active
                .Where(r => r.Kind == kind)
                .OrderBy(r => r.Day).ThenBy(r => r.Note).ThenBy(r => r.Id)
                .Select(r => ToResponse(r, categories, paidIds))
                .ToList();

            var t = RecurringItemService.Totals(active, paidIds);
            return Results.Ok(new RecurringItemsResponse(
                monthString, categoryId,
                Section(RecurringKind.ManualPayment), Section(RecurringKind.DebitOrder), Section(RecurringKind.Income),
                new SectionTotalsResponse(t.ManualPayments, t.ManualPaid, t.ManualUnpaid, t.DebitOrders, t.Income, t.TotalExpenses, t.Net)));
        });

        group.MapPost("", async (SaveRecurringItemRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var (error, validated) = await ValidateAsync(request, userId, db);
            if (error is not null) return error;

            var rule = new RecurringRule
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Start = MonthKey.FromDate(DateOnly.FromDateTime(DateTime.UtcNow)).ToString(),
            };
            Apply(rule, validated!);
            db.RecurringRules.Add(rule);
            await db.SaveChangesAsync();
            return Results.Created($"/api/recurring-items/{rule.Id}", new CreateTransactionResponse(rule.Id));
        });

        group.MapPut("/{id:guid}", async (Guid id, SaveRecurringItemRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var rule = await db.RecurringRules.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (rule is null) return Results.NotFound();

            var (error, validated) = await ValidateAsync(request, userId, db);
            if (error is not null) return error;

            var leavingManual = rule.Kind == RecurringKind.ManualPayment && validated!.Kind != RecurringKind.ManualPayment;
            Apply(rule, validated!);
            if (leavingManual)
                db.RecurringItemPayments.RemoveRange(db.RecurringItemPayments.Where(p => p.RecurringRuleId == id));
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var rule = await db.RecurringRules.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (rule is null) return Results.NotFound();

            db.RecurringRules.Remove(rule);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        // Ticks a manual payment as paid (or unpaid) for one month. Idempotent.
        group.MapPut("/{id:guid}/paid/{month}", async (Guid id, string month, SetPaidRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            if (!MonthKey.TryParse(month, out var monthKey))
                return Problem("Invalid month; expected yyyy-MM.");

            var userId = principal.GetUserId();
            var rule = await db.RecurringRules.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (rule is null) return Results.NotFound();
            if (rule.Kind != RecurringKind.ManualPayment)
                return Problem("Only manual payments can be marked as paid.");

            var currentMonth = MonthKey.FromDate(DateOnly.FromDateTime(DateTime.UtcNow));
            if (!MonthKey.TryParse(rule.Start, out var start) || monthKey < start || monthKey > currentMonth)
                return Problem("Month is outside the item's active range.");

            var key = monthKey.ToString();
            var existing = await db.RecurringItemPayments.FirstOrDefaultAsync(p => p.RecurringRuleId == id && p.Month == key);
            if (request.Paid && existing is null)
                db.RecurringItemPayments.Add(new RecurringItemPayment { RecurringRuleId = id, Month = key, PaidAtUtc = DateTime.UtcNow });
            else if (!request.Paid && existing is not null)
                db.RecurringItemPayments.Remove(existing);

            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private sealed record Validated(RecurringKind Kind, decimal Amount, string Note, Guid? CategoryId, int Day);

    private static async Task<(IResult? Error, Validated? Value)> ValidateAsync(SaveRecurringItemRequest request, string userId, AppDbContext db)
    {
        if (!Mapping.TryParseKind(request.Kind, out var kind))
            return (Problem("Invalid kind; expected manualPayment, debitOrder or income."), null);
        if (!(request.Amount > 0))
            return (Problem("Enter an amount greater than zero."), null);
        if (request.Day < 1 || request.Day > 31)
            return (Problem("Day must be between 1 and 31."), null);

        var note = request.Note?.Trim() ?? string.Empty;
        if (note.Length > MaxNoteLength)
            return (Problem($"Note must be at most {MaxNoteLength} characters."), null);
        if (kind == RecurringKind.Income && note.Length == 0)
            return (Problem("Income needs a description."), null);
        if (note.Length == 0) note = "Expense";

        // Income is never categorised, matching existing transaction behaviour.
        var categoryId = kind == RecurringKind.Income ? null : request.CategoryId;
        if (categoryId is not null && !await db.Categories.AnyAsync(c => c.Id == categoryId && c.UserId == userId))
            return (Problem("Unknown category."), null);

        return (null, new Validated(kind, request.Amount, note, categoryId, request.Day));
    }

    private static void Apply(RecurringRule rule, Validated v)
    {
        rule.Kind = v.Kind;
        rule.Type = v.Kind.ToTransactionType();
        rule.Amount = v.Amount;
        rule.Note = v.Note;
        rule.CategoryId = v.CategoryId;
        rule.Day = v.Day;
    }

    private static RecurringItemResponse ToResponse(RecurringRule r, Dictionary<Guid, Category> categories, HashSet<Guid> paidIds)
    {
        Category? category = r.CategoryId.HasValue && categories.TryGetValue(r.CategoryId.Value, out var c) ? c : null;
        return new RecurringItemResponse(
            r.Id, r.Kind.ToWireString(), r.Amount, r.Note ?? string.Empty,
            r.CategoryId, category?.Name, category?.Color, r.Day, r.Start,
            r.Kind == RecurringKind.ManualPayment ? paidIds.Contains(r.Id) : null);
    }

    private static IResult Problem(string title) => Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: title);
}
