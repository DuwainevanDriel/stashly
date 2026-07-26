using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Tests;

public class MonthAggregationServiceTests
{
    private readonly MonthAggregationService _sut = new();

    private static Transaction Tx(TransactionType type, decimal amount, Guid? categoryId = null) => new()
    {
        Id = Guid.NewGuid(),
        UserId = "user-1",
        Type = type,
        Amount = amount,
        Note = "tx",
        CategoryId = categoryId,
        Date = new DateOnly(2026, 7, 15),
    };

    private static Category Cat(Guid id, string name, string color) => new() { Id = id, UserId = "user-1", Name = name, Color = color };

    [Fact]
    public void ComputesIncomeExpenseNet_Correctly()
    {
        var groceries = Guid.NewGuid();
        var txs = new List<Transaction>
        {
            Tx(TransactionType.Income, 30000m),
            Tx(TransactionType.Expense, 250.50m, groceries),
            Tx(TransactionType.Expense, 100m, groceries),
        };
        var categories = new List<Category> { Cat(groceries, "Groceries", "#5B8C51") };

        var result = _sut.Summarize(txs, categories);

        Assert.Equal(30000m, result.Income);
        Assert.Equal(350.50m, result.Expense);
        Assert.Equal(29649.50m, result.Net);
    }

    [Fact]
    public void EmptyMonth_YieldsAllZeros_NoDivideByZero()
    {
        var result = _sut.Summarize([], []);

        Assert.Equal(0m, result.Income);
        Assert.Equal(0m, result.Expense);
        Assert.Equal(0m, result.Net);
        Assert.Empty(result.CategorySpend);
    }

    [Fact]
    public void CategorySpend_SortedDescending_WithCorrectPercentages()
    {
        var groceries = Guid.NewGuid();
        var dining = Guid.NewGuid();
        var txs = new List<Transaction>
        {
            Tx(TransactionType.Expense, 100m, dining),
            Tx(TransactionType.Expense, 300m, groceries),
        };
        var categories = new List<Category> { Cat(groceries, "Groceries", "#5B8C51"), Cat(dining, "Dining", "#C99339") };

        var result = _sut.Summarize(txs, categories);

        Assert.Equal(2, result.CategorySpend.Count);
        Assert.Equal("Groceries", result.CategorySpend[0].Name);
        Assert.Equal(75m, result.CategorySpend[0].PercentOfExpense);
        Assert.Equal("Dining", result.CategorySpend[1].Name);
        Assert.Equal(25m, result.CategorySpend[1].PercentOfExpense);
    }

    [Fact]
    public void ExpenseWithNullCategory_GroupsAsOther_WithoutThrowing()
    {
        var txs = new List<Transaction> { Tx(TransactionType.Expense, 250.50m, categoryId: null) };

        var result = _sut.Summarize(txs, []);

        var spend = Assert.Single(result.CategorySpend);
        Assert.Null(spend.CategoryId);
        Assert.Equal("Other", spend.Name);
        Assert.Equal(250.50m, spend.Amount);
        Assert.Equal(100m, spend.PercentOfExpense);
    }

    [Fact]
    public void MixedCategorizedAndUncategorized_BothGroupCorrectly()
    {
        var groceries = Guid.NewGuid();
        var txs = new List<Transaction>
        {
            Tx(TransactionType.Expense, 300m, groceries),
            Tx(TransactionType.Expense, 100m, categoryId: null),
        };
        var categories = new List<Category> { Cat(groceries, "Groceries", "#5B8C51") };

        var result = _sut.Summarize(txs, categories);

        Assert.Equal(2, result.CategorySpend.Count);
        Assert.Equal(400m, result.Expense);
        Assert.Contains(result.CategorySpend, s => s.Name == "Groceries" && s.Amount == 300m);
        Assert.Contains(result.CategorySpend, s => s.Name == "Other" && s.CategoryId == null && s.Amount == 100m);
    }
}
