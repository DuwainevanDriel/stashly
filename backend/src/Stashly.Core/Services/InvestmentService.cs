using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public class InvestmentService : IInvestmentService
{
    public InvestmentSummary Calculate(
        decimal net,
        IReadOnlyList<Transaction> monthTransactions,
        IReadOnlyList<Transaction> allTransactions,
        IReadOnlyList<Category> categories)
    {
        var investCategoryIds = categories.Where(c => c.Invest).Select(c => c.Id).ToHashSet();

        bool IsInvestment(Transaction t) =>
            t.Type == TransactionType.Expense && t.CategoryId.HasValue && investCategoryIds.Contains(t.CategoryId.Value);

        var investMonth = monthTransactions.Where(IsInvestment).Sum(t => t.Amount);
        var investAll = allTransactions.Where(IsInvestment).Sum(t => t.Amount);
        var kept = net + investMonth;

        return new InvestmentSummary(investMonth, investAll, kept);
    }
}
