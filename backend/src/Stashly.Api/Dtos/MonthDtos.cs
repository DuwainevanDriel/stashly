namespace Stashly.Api.Dtos;

public record CategorySpendResponse(Guid? CategoryId, string Name, string Color, decimal Amount, decimal PercentOfExpense);
public record BudgetProgressResponse(Guid CategoryId, string Name, string Color, decimal? BudgetAmount, decimal Spent, string Status);

public record MonthSummaryResponse(
    string Month,
    string FirstMonth,
    bool CanPrev,
    bool CanNext,
    decimal Income,
    decimal Expense,
    decimal Net,
    decimal InvestMonth,
    decimal InvestAll,
    decimal Kept,
    List<CategorySpendResponse> CategorySpend,
    List<TransactionResponse> Transactions,
    List<BudgetProgressResponse> Budgets);
