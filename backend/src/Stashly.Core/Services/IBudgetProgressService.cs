using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public enum BudgetStatus
{
    NoBudget,
    Normal,
    NearLimit,
    Over,
}

public record BudgetProgress(Guid CategoryId, string Name, string Color, decimal? BudgetAmount, decimal Spent, BudgetStatus Status);

public interface IBudgetProgressService
{
    /// <summary>
    /// Per-category spent/budget/status. Thresholds are strict inequalities, matching
    /// the original: over = pct &gt; 100 (not &gt;=), near-limit = pct &gt; 85 (not &gt;=).
    /// Exactly 100% spent is NearLimit, not Over.
    /// </summary>
    IReadOnlyList<BudgetProgress> Calculate(
        IReadOnlyList<Category> categories,
        IReadOnlyDictionary<Guid, decimal> budgets,
        IReadOnlyDictionary<Guid, decimal> spentByCategory);
}
