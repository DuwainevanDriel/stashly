using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public record CategorySpend(Guid? CategoryId, string Name, string Color, decimal Amount, decimal PercentOfExpense);

public record MonthAggregate(decimal Income, decimal Expense, decimal Net, IReadOnlyList<CategorySpend> CategorySpend);

public interface IMonthAggregationService
{
    /// <summary>Income/expense/net totals and the category-spend breakdown (sorted desc) for one month's transactions.</summary>
    MonthAggregate Summarize(IReadOnlyList<Transaction> monthTransactions, IReadOnlyList<Category> categories);
}
