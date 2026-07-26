using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Tests;

public class InvestmentServiceTests
{
    private readonly InvestmentService _sut = new();

    private static Transaction Tx(TransactionType type, decimal amount, Guid? categoryId) => new()
    {
        Id = Guid.NewGuid(),
        UserId = "user-1",
        Type = type,
        Amount = amount,
        Note = "tx",
        CategoryId = categoryId,
        Date = new DateOnly(2026, 7, 15),
    };

    private static Category Cat(Guid id, bool invest) => new() { Id = id, UserId = "user-1", Name = "Cat", Color = "#000", Invest = invest };

    [Fact]
    public void InvestMonth_SumsOnlyExpenseTransactionsInInvestCategories()
    {
        var investCat = Guid.NewGuid();
        var normalCat = Guid.NewGuid();
        var monthTx = new List<Transaction>
        {
            Tx(TransactionType.Expense, 2000m, investCat),
            Tx(TransactionType.Expense, 500m, normalCat),
        };
        var categories = new List<Category> { Cat(investCat, invest: true), Cat(normalCat, invest: false) };

        var result = _sut.Calculate(net: 0m, monthTx, monthTx, categories);

        Assert.Equal(2000m, result.InvestMonth);
    }

    [Fact]
    public void InvestAll_SumsAcrossAllTransactions_NotJustCurrentMonth()
    {
        var investCat = Guid.NewGuid();
        var categories = new List<Category> { Cat(investCat, invest: true) };
        var monthTx = new List<Transaction> { Tx(TransactionType.Expense, 2000m, investCat) };
        var allTx = new List<Transaction>
        {
            Tx(TransactionType.Expense, 2000m, investCat),
            Tx(TransactionType.Expense, 1500m, investCat), // from a prior month
        };

        var result = _sut.Calculate(net: 0m, monthTx, allTx, categories);

        Assert.Equal(2000m, result.InvestMonth);
        Assert.Equal(3500m, result.InvestAll);
    }

    [Fact]
    public void Kept_EqualsNetPlusInvestMonth()
    {
        var investCat = Guid.NewGuid();
        var categories = new List<Category> { Cat(investCat, invest: true) };
        var monthTx = new List<Transaction> { Tx(TransactionType.Expense, 2000m, investCat) };

        var result = _sut.Calculate(net: 29749.50m, monthTx, monthTx, categories);

        Assert.Equal(31749.50m, result.Kept);
    }

    [Fact]
    public void NonInvestmentCategory_ExcludedEvenIfLargeAmount()
    {
        var normalCat = Guid.NewGuid();
        var categories = new List<Category> { Cat(normalCat, invest: false) };
        var monthTx = new List<Transaction> { Tx(TransactionType.Expense, 100000m, normalCat) };

        var result = _sut.Calculate(net: 0m, monthTx, monthTx, categories);

        Assert.Equal(0m, result.InvestMonth);
        Assert.Equal(0m, result.InvestAll);
    }

    [Fact]
    public void IncomeTransaction_NeverCountedAsInvestment_EvenInInvestCategory()
    {
        var investCat = Guid.NewGuid();
        var categories = new List<Category> { Cat(investCat, invest: true) };
        var monthTx = new List<Transaction> { Tx(TransactionType.Income, 5000m, investCat) };

        var result = _sut.Calculate(net: 5000m, monthTx, monthTx, categories);

        Assert.Equal(0m, result.InvestMonth);
        Assert.Equal(0m, result.InvestAll);
        Assert.Equal(5000m, result.Kept);
    }

    [Fact]
    public void UncategorizedExpense_NeverCountedAsInvestment()
    {
        var monthTx = new List<Transaction> { Tx(TransactionType.Expense, 500m, categoryId: null) };

        var result = _sut.Calculate(net: 0m, monthTx, monthTx, []);

        Assert.Equal(0m, result.InvestMonth);
    }
}
