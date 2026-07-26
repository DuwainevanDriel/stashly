using Microsoft.EntityFrameworkCore;
using Stashly.Core.Entities;
using Stashly.Infrastructure.Data;
using Stashly.Infrastructure.Identity;

namespace Stashly.Tests;

/// <summary>
/// Verifies the FK delete-behavior configured in AppDbContext.OnModelCreating actually
/// takes effect at the SQLite level (not just in EF's in-memory change tracker), since
/// that behavior is what point 6/8 of the domain logic (category deletion, "stop
/// repeating") relies on instead of manual row-by-row reassignment.
/// </summary>
[Trait("Category", "Integration")]
public class CategoryDeletionIntegrationTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"stashly-test-{Guid.NewGuid():N}.db");
    private readonly AppDbContext _db;

    public CategoryDeletionIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
        GC.SuppressFinalize(this);
    }

    private async Task<(AppUser user, Category category)> SeedUserWithCategoryAsync()
    {
        var user = new AppUser { Id = Guid.NewGuid().ToString(), UserName = "u@test.com", Email = "u@test.com", FirstMonth = "2026-07" };
        _db.Users.Add(user);
        var category = new Category { Id = Guid.NewGuid(), UserId = user.Id, Name = "Groceries", Color = "#5B8C51" };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return (user, category);
    }

    [Fact]
    public async Task DeletingCategory_NullsOutDependentTransactions()
    {
        var (user, category) = await SeedUserWithCategoryAsync();
        var tx = new Transaction { Id = Guid.NewGuid(), UserId = user.Id, Type = TransactionType.Expense, Amount = 100m, Note = "x", CategoryId = category.Id, Date = new DateOnly(2026, 7, 1) };
        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        // Fresh context to prove this is a real DB-level effect, not just in-memory change tracker fixup.
        await using var verifyDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options);
        var reloaded = await verifyDb.Transactions.SingleAsync(t => t.Id == tx.Id);
        Assert.Null(reloaded.CategoryId);
    }

    [Fact]
    public async Task DeletingCategory_NullsOutDependentRecurringRules()
    {
        var (user, category) = await SeedUserWithCategoryAsync();
        var rule = new RecurringRule { Id = Guid.NewGuid(), UserId = user.Id, Type = TransactionType.Expense, Amount = 100m, CategoryId = category.Id, Day = 1, Start = "2026-07" };
        _db.RecurringRules.Add(rule);
        await _db.SaveChangesAsync();

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        await using var verifyDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options);
        var reloaded = await verifyDb.RecurringRules.SingleAsync(r => r.Id == rule.Id);
        Assert.Null(reloaded.CategoryId);
    }

    [Fact]
    public async Task DeletingCategory_RemovesItsBudgetRow()
    {
        var (user, category) = await SeedUserWithCategoryAsync();
        _db.Budgets.Add(new Budget { CategoryId = category.Id, UserId = user.Id, Amount = 500m });
        await _db.SaveChangesAsync();

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        await using var verifyDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options);
        Assert.False(await verifyDb.Budgets.AnyAsync(b => b.CategoryId == category.Id));
    }

    [Fact]
    public async Task DeletingRecurringRule_NullsRecurringRuleIdOnGeneratedTransactions_ButKeepsThem()
    {
        var user = new AppUser { Id = Guid.NewGuid().ToString(), UserName = "u2@test.com", Email = "u2@test.com", FirstMonth = "2026-07" };
        _db.Users.Add(user);
        var rule = new RecurringRule { Id = Guid.NewGuid(), UserId = user.Id, Type = TransactionType.Income, Amount = 28500m, Day = 1, Start = "2026-07" };
        _db.RecurringRules.Add(rule);
        var tx = new Transaction { Id = Guid.NewGuid(), UserId = user.Id, Type = TransactionType.Income, Amount = 28500m, Note = "Salary", Date = new DateOnly(2026, 7, 1), RecurringRuleId = rule.Id };
        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        _db.RecurringRules.Remove(rule);
        await _db.SaveChangesAsync();

        await using var verifyDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options);
        var reloaded = await verifyDb.Transactions.SingleAsync(t => t.Id == tx.Id);
        Assert.Null(reloaded.RecurringRuleId);
    }
}
