using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Core.Entities;
using Stashly.Infrastructure.Data;

namespace Stashly.Api.Endpoints;

public static class TransactionEndpoints
{
    public static void MapTransactionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/transactions").RequireAuthorization();

        group.MapPost("", async (CreateTransactionRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            if (!(request.Amount > 0))
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Enter an amount greater than zero.");
            if (!Mapping.TryParseTransactionType(request.Type, out var type))
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid transaction type.");

            var userId = principal.GetUserId();
            var isExpense = type == TransactionType.Expense;
            var note = string.IsNullOrWhiteSpace(request.Note) ? (isExpense ? "Expense" : "Income") : request.Note.Trim();
            var categoryId = isExpense ? request.CategoryId : null;

            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Type = type,
                Amount = request.Amount,
                Note = note,
                CategoryId = categoryId,
                Date = request.Date,
            };

            if (request.RepeatMonthly)
            {
                var rule = new RecurringRule
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Type = type,
                    Kind = isExpense ? RecurringKind.DebitOrder : RecurringKind.Income,
                    Amount = request.Amount,
                    Note = note,
                    CategoryId = categoryId,
                    Day = request.Date.Day,
                    Start = $"{request.Date.Year:D4}-{request.Date.Month:D2}",
                };
                db.RecurringRules.Add(rule);
                tx.RecurringRuleId = rule.Id;
            }

            db.Transactions.Add(tx);
            await db.SaveChangesAsync();

            return Results.Created($"/api/transactions/{tx.Id}", new CreateTransactionResponse(tx.Id));
        });

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var tx = await db.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (tx is null) return Results.NotFound();

            db.Transactions.Remove(tx);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
