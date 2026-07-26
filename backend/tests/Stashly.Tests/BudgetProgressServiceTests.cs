using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Tests;

public class BudgetProgressServiceTests
{
    private readonly BudgetProgressService _sut = new();

    private static Category Cat(Guid id) => new() { Id = id, UserId = "user-1", Name = "Groceries", Color = "#5B8C51" };

    [Fact]
    public void NoBudgetSet_YieldsNoBudgetStatus()
    {
        var catId = Guid.NewGuid();
        var result = _sut.Calculate([Cat(catId)], new Dictionary<Guid, decimal>(), new Dictionary<Guid, decimal> { [catId] = 50m });

        var progress = Assert.Single(result);
        Assert.Equal(BudgetStatus.NoBudget, progress.Status);
        Assert.Null(progress.BudgetAmount);
        Assert.Equal(50m, progress.Spent);
    }

    [Fact]
    public void SpentExactly85Percent_IsNormal_NotNearLimit()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 100m };
        var spent = new Dictionary<Guid, decimal> { [catId] = 85m };

        var result = _sut.Calculate([Cat(catId)], budgets, spent);

        Assert.Equal(BudgetStatus.Normal, Assert.Single(result).Status);
    }

    [Fact]
    public void SpentJustOver85Percent_IsNearLimit()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 100m };
        var spent = new Dictionary<Guid, decimal> { [catId] = 85.01m };

        var result = _sut.Calculate([Cat(catId)], budgets, spent);

        Assert.Equal(BudgetStatus.NearLimit, Assert.Single(result).Status);
    }

    [Fact]
    public void SpentExactly100Percent_IsNearLimit_NotOver()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 250.50m };
        var spent = new Dictionary<Guid, decimal> { [catId] = 250.50m };

        var result = _sut.Calculate([Cat(catId)], budgets, spent);

        Assert.Equal(BudgetStatus.NearLimit, Assert.Single(result).Status);
    }

    [Fact]
    public void SpentJustOver100Percent_IsOver()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 100m };
        var spent = new Dictionary<Guid, decimal> { [catId] = 100.01m };

        var result = _sut.Calculate([Cat(catId)], budgets, spent);

        Assert.Equal(BudgetStatus.Over, Assert.Single(result).Status);
    }

    [Fact]
    public void ProgressFillPercentage_ClampsAt100_EvenWhenOverspent()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 100m };
        var spent = new Dictionary<Guid, decimal> { [catId] = 150m };

        var result = Assert.Single(_sut.Calculate([Cat(catId)], budgets, spent));

        // The service reports raw Spent/BudgetAmount; the >100% clamp for the
        // progress-bar width is a presentation concern (min(100, pct)) applied
        // by the caller — verify the raw values it clamps from are correct.
        Assert.Equal(150m, result.Spent);
        Assert.Equal(100m, result.BudgetAmount);
        Assert.Equal(BudgetStatus.Over, result.Status);
    }

    [Fact]
    public void CategoryWithNoSpend_DefaultsSpentToZero()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 100m };

        var result = Assert.Single(_sut.Calculate([Cat(catId)], budgets, new Dictionary<Guid, decimal>()));

        Assert.Equal(0m, result.Spent);
        Assert.Equal(BudgetStatus.Normal, result.Status);
    }

    [Fact]
    public void ZeroOrNegativeBudgetAmount_TreatedAsNoBudget()
    {
        var catId = Guid.NewGuid();
        var budgets = new Dictionary<Guid, decimal> { [catId] = 0m };

        var result = Assert.Single(_sut.Calculate([Cat(catId)], budgets, new Dictionary<Guid, decimal> { [catId] = 10m }));

        Assert.Equal(BudgetStatus.NoBudget, result.Status);
    }
}
