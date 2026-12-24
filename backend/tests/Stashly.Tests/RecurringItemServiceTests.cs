using Stashly.Core;
using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Tests;

public class RecurringItemServiceTests
{
    private static RecurringRule Item(RecurringKind kind, decimal amount, Guid? cat = null, string start = "2026-01") => new()
    {
        Id = Guid.NewGuid(), UserId = "u", Kind = kind, Type = kind.ToTransactionType(),
        Amount = amount, CategoryId = cat, Day = 1, Start = start,
    };

    [Fact]
    public void ActiveInMonth_ExcludesItemsStartingLater_AndFiltersByCategory()
    {
        var a = Guid.NewGuid();
        var inCat = Item(RecurringKind.DebitOrder, 10, a);
        var other = Item(RecurringKind.DebitOrder, 20, Guid.NewGuid());
        var future = Item(RecurringKind.DebitOrder, 30, a, "2026-09");

        var all = RecurringItemService.ActiveInMonth([inCat, other, future], new MonthKey(2026, 5));
        Assert.Equal(2, all.Count);

        var filtered = RecurringItemService.ActiveInMonth([inCat, other, future], new MonthKey(2026, 5), a);
        Assert.Same(inCat, Assert.Single(filtered));
    }

    [Fact]
    public void Totals_SplitBySection_AndTrackPaid()
    {
        var m1 = Item(RecurringKind.ManualPayment, 100);
        var m2 = Item(RecurringKind.ManualPayment, 50);
        var d = Item(RecurringKind.DebitOrder, 200);
        var i = Item(RecurringKind.Income, 600);

        var t = RecurringItemService.Totals([m1, m2, d, i], new HashSet<Guid> { m1.Id });

        Assert.Equal(150m, t.ManualPayments);
        Assert.Equal(100m, t.ManualPaid);
        Assert.Equal(50m, t.ManualUnpaid);
        Assert.Equal(200m, t.DebitOrders);
        Assert.Equal(600m, t.Income);
        Assert.Equal(350m, t.TotalExpenses);
        Assert.Equal(250m, t.Net);
    }

    [Fact]
    public void SpentByCategory_SumsExpenseKindsOnly_AndFeedsBudgetProgress()
    {
        var cat = Guid.NewGuid();
        var items = new[]
        {
            Item(RecurringKind.ManualPayment, 60, cat),
            Item(RecurringKind.DebitOrder, 30, cat),
            Item(RecurringKind.Income, 999, cat),
            Item(RecurringKind.DebitOrder, 500, cat, "2027-01"),
        };

        var spent = RecurringItemService.SpentByCategory(items, new MonthKey(2026, 5));
        Assert.Equal(90m, spent[cat]);

        var category = new Category { Id = cat, UserId = "u", Name = "Bills", Color = "#fff" };
        var progress = Assert.Single(new BudgetProgressService().Calculate([category], new Dictionary<Guid, decimal> { [cat] = 100m }, spent));
        Assert.Equal(BudgetStatus.NearLimit, progress.Status);
        Assert.Equal(90m, progress.Spent);
    }
}
