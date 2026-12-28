using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Core;
using Stashly.Core.Entities;
using Stashly.Core.Services;
using Stashly.Infrastructure.Data;
using Stashly.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Stashly.Api.Endpoints;

public static class MonthEndpoints
{
    public static void MapMonthEndpoints(this WebApplication app)
    {
        app.MapGet("/api/months/{month}", async (
            string month,
            ClaimsPrincipal principal,
            AppDbContext db,
            UserManager<AppUser> userManager,
            IRecurringMaterializationService materializationService,
            IMonthAggregationService aggregationService,
            IInvestmentService investmentService,
            IBudgetProgressService budgetProgressService) =>
        {
            if (!MonthKey.TryParse(month, out var monthKey))
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid month; expected yyyy-MM.");

            var userId = principal.GetUserId();
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return Results.NotFound();

            var firstMonth = MonthKey.Parse(user.FirstMonth);
            var currentRealMonth = MonthKey.FromDate(DateOnly.FromDateTime(DateTime.UtcNow));

            if (monthKey < firstMonth || monthKey > currentRealMonth)
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Month is outside the valid range.");

            var alreadySeeded = await db.SeededMonths.AnyAsync(s => s.UserId == userId && s.Month == monthKey.ToString());
            if (!alreadySeeded)
            {
                var rules = await db.RecurringRules.Where(r => r.UserId == userId).ToListAsync();
                var generated = materializationService.MaterializeMonth(monthKey, firstMonth, currentRealMonth, alreadySeeded, rules);
                if (generated.Count > 0) db.Transactions.AddRange(generated);
                db.SeededMonths.Add(new SeededMonth { UserId = userId, Month = monthKey.ToString() });
                await db.SaveChangesAsync();
            }

            var categories = await db.Categories.Where(c => c.UserId == userId).ToListAsync();
            var categoryMap = categories.ToDictionary(c => c.Id);
            var investCategoryIds = categories.Where(c => c.Invest).Select(c => c.Id).ToHashSet();

            var monthStart = new DateOnly(monthKey.Year, monthKey.Month, 1);
            var monthEnd = monthStart.AddMonths(1);
            var monthTx = await db.Transactions
                .Where(t => t.UserId == userId && t.Date >= monthStart && t.Date < monthEnd)
                .ToListAsync();

            var allInvestTx = await db.Transactions
                .Where(t => t.UserId == userId && t.Type == TransactionType.Expense
                    && t.CategoryId != null && investCategoryIds.Contains(t.CategoryId!.Value))
                .ToListAsync();

            var budgets = await db.Budgets.Where(b => b.UserId == userId).ToDictionaryAsync(b => b.CategoryId, b => b.Amount);

            // Budgets compare against the month's recurring expense items (manual payments + debit orders).
            var recurringItems = await db.RecurringRules.Where(r => r.UserId == userId).ToListAsync();
            var spentByCategory = RecurringItemService.SpentByCategory(recurringItems, monthKey);

            var aggregate = aggregationService.Summarize(monthTx, categories);
            var investSummary = investmentService.Calculate(aggregate.Net, monthTx, allInvestTx, categories);
            var budgetProgress = budgetProgressService.Calculate(categories, budgets, spentByCategory);

            var transactions = monthTx
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .Select(t =>
                {
                    Category? category = t.CategoryId.HasValue && categoryMap.TryGetValue(t.CategoryId.Value, out var c) ? c : null;
                    var isInvestment = t.Type == TransactionType.Expense && t.CategoryId.HasValue && investCategoryIds.Contains(t.CategoryId.Value);
                    return new TransactionResponse(
                        t.Id, t.Type.ToWireString(), t.Amount, t.Note, t.Date,
                        t.CategoryId, category?.Name, category?.Color, t.RecurringRuleId, isInvestment);
                })
                .ToList();

            var categorySpend = aggregate.CategorySpend
                .Select(cs => new CategorySpendResponse(cs.CategoryId, cs.Name, cs.Color, cs.Amount, cs.PercentOfExpense))
                .ToList();

            var budgetResponses = budgetProgress
                .Select(b => new BudgetProgressResponse(b.CategoryId, b.Name, b.Color, b.BudgetAmount, b.Spent, b.Status.ToWireString()))
                .ToList();

            var response = new MonthSummaryResponse(
                monthKey.ToString(), firstMonth.ToString(),
                CanPrev: monthKey > firstMonth, CanNext: monthKey < currentRealMonth,
                aggregate.Income, aggregate.Expense, aggregate.Net,
                investSummary.InvestMonth, investSummary.InvestAll, investSummary.Kept,
                categorySpend, transactions, budgetResponses);

            return Results.Ok(response);
        }).RequireAuthorization();
    }
}
