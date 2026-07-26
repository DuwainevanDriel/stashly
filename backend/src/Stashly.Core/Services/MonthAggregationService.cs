using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public class MonthAggregationService : IMonthAggregationService
{
    // Sentinel standing in for "no category" — Dictionary<TKey,TValue> throws
    // ArgumentNullException on a null key even when TKey is Nullable<Guid>, a value
    // type, so a real key is needed. Guid.Empty never collides with a generated Guid.
    private static readonly Guid NoCategory = Guid.Empty;

    public MonthAggregate Summarize(IReadOnlyList<Transaction> monthTransactions, IReadOnlyList<Category> categories)
    {
        var categoryMap = categories.ToDictionary(c => c.Id);

        decimal income = monthTransactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        decimal expense = monthTransactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        decimal net = income - expense;

        var byCategory = new Dictionary<Guid, decimal>();
        foreach (var t in monthTransactions.Where(t => t.Type == TransactionType.Expense))
        {
            var key = t.CategoryId ?? NoCategory;
            byCategory.TryGetValue(key, out var current);
            byCategory[key] = current + t.Amount;
        }

        var spend = byCategory
            .Select(kv =>
            {
                var name = "Other";
                var color = "#8B867A";
                if (kv.Key != NoCategory && categoryMap.TryGetValue(kv.Key, out var cat))
                {
                    name = cat.Name;
                    color = cat.Color;
                }
                var pct = expense > 0 ? kv.Value / expense * 100 : 0m;
                var categoryId = kv.Key == NoCategory ? (Guid?)null : kv.Key;
                return new CategorySpend(categoryId, name, color, kv.Value, pct);
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        return new MonthAggregate(income, expense, net, spend);
    }
}
