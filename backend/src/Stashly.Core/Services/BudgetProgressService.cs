using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public class BudgetProgressService : IBudgetProgressService
{
    public IReadOnlyList<BudgetProgress> Calculate(
        IReadOnlyList<Category> categories,
        IReadOnlyDictionary<Guid, decimal> budgets,
        IReadOnlyDictionary<Guid, decimal> spentByCategory)
    {
        var result = new List<BudgetProgress>();
        foreach (var c in categories)
        {
            spentByCategory.TryGetValue(c.Id, out var spent);
            var hasBudget = budgets.TryGetValue(c.Id, out var budgetAmount) && budgetAmount > 0;

            BudgetStatus status;
            if (!hasBudget)
            {
                status = BudgetStatus.NoBudget;
            }
            else
            {
                var pct = spent / budgetAmount * 100m;
                status = pct > 100m ? BudgetStatus.Over : pct > 85m ? BudgetStatus.NearLimit : BudgetStatus.Normal;
            }

            result.Add(new BudgetProgress(c.Id, c.Name, c.Color, hasBudget ? budgetAmount : null, spent, status));
        }
        return result;
    }
}
