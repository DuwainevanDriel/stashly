using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Stashly.Core.Entities;
using Stashly.Infrastructure.Data;
using Stashly.Infrastructure.Identity;

namespace Stashly.Tests;

[Trait("Category", "Integration")]
public class RecurringItemPersistenceTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"stashly-test-{Guid.NewGuid():N}.db");

    private AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options;
        return new AppDbContext(options);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task Migration_MapsExistingRules_WithoutLosingData()
    {
        string userId = Guid.NewGuid().ToString();
        var expenseId = Guid.NewGuid();
        var incomeId = Guid.NewGuid();
        var txId = Guid.NewGuid();

        using (var db = NewDb())
        {
            // Bring the schema to the state before this feature, then insert legacy data.
            var migrator = db.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>();
            await migrator.MigrateAsync("20260724211210_InitialCreate");
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO AspNetUsers (Id, FirstMonth, Currency, AccentColor, AccessFailedCount, EmailConfirmed, LockoutEnabled, PhoneNumberConfirmed, TwoFactorEnabled) VALUES ({0}, '2026-01', 0, '#1B7A53', 0, 0, 0, 0, 0)", userId);
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO RecurringRules (Id, UserId, Type, Amount, Note, Day, Start) VALUES ({0}, {1}, 1, 10, 'rent', 1, '2026-01'), ({2}, {1}, 0, 20, 'salary', 25, '2026-01')",
                expenseId, userId, incomeId);
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO Transactions (Id, UserId, Type, Amount, Note, Date) VALUES ({0}, {1}, 1, 5, 'one-off', '2026-01-03')", txId, userId);
        }

        using (var db = NewDb())
        {
            await db.Database.MigrateAsync();
            var rules = await db.RecurringRules.ToDictionaryAsync(r => r.Id);
            Assert.Equal(RecurringKind.DebitOrder, rules[expenseId].Kind);
            Assert.Equal(RecurringKind.Income, rules[incomeId].Kind);
            Assert.Equal(10m, rules[expenseId].Amount);
            Assert.True(await db.Transactions.AnyAsync(t => t.Id == txId));
        }
    }

    [Fact]
    public async Task ManualPayment_KindZero_IsPersistedAsIs_AndPaidRowsCascadeOnDelete()
    {
        using var db = NewDb();
        await db.Database.MigrateAsync();
        var user = new AppUser { Id = Guid.NewGuid().ToString(), UserName = "u@test.com", Email = "u@test.com", FirstMonth = "2026-01" };
        db.Users.Add(user);
        var rule = new RecurringRule { Id = Guid.NewGuid(), UserId = user.Id, Kind = RecurringKind.ManualPayment, Type = TransactionType.Expense, Amount = 1m, Day = 1, Start = "2026-01" };
        db.RecurringRules.Add(rule);
        db.RecurringItemPayments.AddRange(
            new RecurringItemPayment { RecurringRuleId = rule.Id, Month = "2026-01", PaidAtUtc = DateTime.UtcNow });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        Assert.Equal(RecurringKind.ManualPayment, (await db.RecurringRules.SingleAsync()).Kind);
        // Paid in January does not make February paid: state is keyed per month.
        Assert.False(await db.RecurringItemPayments.AnyAsync(p => p.Month == "2026-02"));

        db.RecurringRules.Remove(await db.RecurringRules.SingleAsync());
        await db.SaveChangesAsync();
        Assert.Empty(db.RecurringItemPayments);
    }
}
