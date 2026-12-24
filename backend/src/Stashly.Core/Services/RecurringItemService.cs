using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public record SectionTotals(
    decimal ManualPayments,
    decimal ManualPaid,
    decimal ManualUnpaid,
    decimal DebitOrders,
    decimal Income,
    decimal TotalExpenses,
    decimal Net);

/// <summary>Pure logic over the flat recurring-item list for one month.</summary>
public static class RecurringItemService
{
    /// <summary>Items in effect for <paramref name="month"/> (started on or before it), optionally limited to one category.</summary>
    public static IReadOnlyList<RecurringRule> ActiveInMonth(IEnumerable<RecurringRule> items, MonthKey month, Guid? categoryId = null) =>
        items
            .Where(r => MonthKey.TryParse(r.Start, out var start) && start <= month)
            .Where(r => categoryId is null || r.CategoryId == categoryId)
            .ToList();

    public static SectionTotals Totals(IEnumerable<RecurringRule> activeItems, IReadOnlySet<Guid> paidItemIds)
    {
        decimal manual = 0, manualPaid = 0, debit = 0, income = 0;
        foreach (var r in activeItems)
        {
            switch (r.Kind)
            {
                case RecurringKind.ManualPayment:
                    manual += r.Amount;
                    if (paidItemIds.Contains(r.Id)) manualPaid += r.Amount;
                    break;
                case RecurringKind.DebitOrder: debit += r.Amount; break;
                case RecurringKind.Income: income += r.Amount; break;
            }
        }
        var expenses = manual + debit;
        return new SectionTotals(manual, manualPaid, manual - manualPaid, debit, income, expenses, income - expenses);
    }

    /// <summary>Per-category expense total (manual + debit order) for the month; feeds <see cref="IBudgetProgressService"/>.</summary>
    public static IReadOnlyDictionary<Guid, decimal> SpentByCategory(IEnumerable<RecurringRule> items, MonthKey month) =>
        ActiveInMonth(items, month)
            .Where(r => r.Kind != RecurringKind.Income && r.CategoryId.HasValue)
            .GroupBy(r => r.CategoryId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));
}
