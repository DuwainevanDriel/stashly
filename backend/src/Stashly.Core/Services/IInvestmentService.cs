using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public record InvestmentSummary(decimal InvestMonth, decimal InvestAll, decimal Kept);

public interface IInvestmentService
{
    /// <summary>
    /// A transaction "counts as investment" iff it's an expense in a category flagged Invest=true.
    /// Kept = net + investMonth ("money you still own — income minus true spending").
    /// </summary>
    InvestmentSummary Calculate(
        decimal net,
        IReadOnlyList<Transaction> monthTransactions,
        IReadOnlyList<Transaction> allTransactions,
        IReadOnlyList<Category> categories);
}
