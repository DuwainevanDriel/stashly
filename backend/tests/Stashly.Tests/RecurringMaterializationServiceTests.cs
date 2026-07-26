using Stashly.Core;
using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Tests;

public class RecurringMaterializationServiceTests
{
    private readonly RecurringMaterializationService _sut = new();

    private static RecurringRule Rule(int day, string start, TransactionType type = TransactionType.Expense, Guid? categoryId = null, decimal amount = 100m) => new()
    {
        Id = Guid.NewGuid(),
        UserId = "user-1",
        Type = type,
        Amount = amount,
        Note = "Rule",
        CategoryId = categoryId,
        Day = day,
        Start = start,
    };

    [Fact]
    public void MaterializesOneTransactionPerRule_WhenStartOnOrBeforeMonth()
    {
        var month = new MonthKey(2026, 7);
        var rule = Rule(day: 5, start: "2026-01");

        var result = _sut.MaterializeMonth(month, new MonthKey(2026, 1), month, alreadySeeded: false, [rule]);

        var tx = Assert.Single(result);
        Assert.Equal(new DateOnly(2026, 7, 5), tx.Date);
        Assert.Equal(rule.Id, tx.RecurringRuleId);
        Assert.Equal(rule.Amount, tx.Amount);
    }

    [Fact]
    public void SkipsRule_WhenStartIsAfterTargetMonth()
    {
        var month = new MonthKey(2026, 7);
        var rule = Rule(day: 5, start: "2026-08");

        var result = _sut.MaterializeMonth(month, new MonthKey(2026, 1), month, alreadySeeded: false, [rule]);

        Assert.Empty(result);
    }

    [Fact]
    public void NoOp_WhenMonthAlreadySeeded()
    {
        var month = new MonthKey(2026, 7);
        var rule = Rule(day: 5, start: "2026-01");

        var result = _sut.MaterializeMonth(month, new MonthKey(2026, 1), month, alreadySeeded: true, [rule]);

        Assert.Empty(result);
    }

    [Fact]
    public void NoOp_WhenMonthBeforeFirstMonth()
    {
        var month = new MonthKey(2025, 12);
        var firstMonth = new MonthKey(2026, 1);
        var rule = Rule(day: 5, start: "2025-01");

        var result = _sut.MaterializeMonth(month, firstMonth, new MonthKey(2026, 7), alreadySeeded: false, [rule]);

        Assert.Empty(result);
    }

    [Fact]
    public void NoOp_WhenMonthAfterCurrentRealMonth()
    {
        var currentRealMonth = new MonthKey(2026, 7);
        var month = new MonthKey(2026, 8);
        var rule = Rule(day: 5, start: "2026-01");

        var result = _sut.MaterializeMonth(month, new MonthKey(2026, 1), currentRealMonth, alreadySeeded: false, [rule]);

        Assert.Empty(result);
    }

    [Theory]
    [InlineData(2026, 2, 31, 28)] // Feb non-leap
    [InlineData(2024, 2, 31, 29)] // Feb leap year
    [InlineData(2026, 4, 31, 30)] // Apr has 30 days
    public void ClampsDayOfMonth_ToDaysInTargetMonth(int year, int month, int ruleDay, int expectedDay)
    {
        var monthKey = new MonthKey(year, month);
        var rule = Rule(day: ruleDay, start: "2020-01");

        var result = _sut.MaterializeMonth(monthKey, new MonthKey(2020, 1), monthKey, alreadySeeded: false, [rule]);

        var tx = Assert.Single(result);
        Assert.Equal(expectedDay, tx.Date.Day);
    }

    [Fact]
    public void MaterializesMultipleRulesIndependently_WithCorrectAmountsAndCategories()
    {
        var month = new MonthKey(2026, 7);
        var catA = Guid.NewGuid();
        var catB = Guid.NewGuid();
        var salary = Rule(day: 1, start: "2026-01", type: TransactionType.Income, amount: 28500m);
        var rent = Rule(day: 1, start: "2026-01", categoryId: catA, amount: 9500m);
        var streaming = Rule(day: 15, start: "2026-06", categoryId: catB, amount: 199m);

        var result = _sut.MaterializeMonth(month, new MonthKey(2026, 1), month, alreadySeeded: false, [salary, rent, streaming]);

        Assert.Equal(3, result.Count);
        Assert.Contains(result, t => t.RecurringRuleId == salary.Id && t.Amount == 28500m && t.Type == TransactionType.Income);
        Assert.Contains(result, t => t.RecurringRuleId == rent.Id && t.CategoryId == catA && t.Amount == 9500m);
        Assert.Contains(result, t => t.RecurringRuleId == streaming.Id && t.CategoryId == catB && t.Amount == 199m);
    }
}
