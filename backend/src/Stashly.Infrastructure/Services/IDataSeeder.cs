namespace Stashly.Infrastructure.Services;

public interface IDataSeeder
{
    /// <summary>
    /// Seeds the 8 default categories (same names/colors/invest-flags as the original
    /// prototype's demo data) for a brand-new user. Deliberately does NOT seed the
    /// original's fake demo transactions/recurring rules/budgets — those existed only
    /// to make a single-user localStorage demo look alive, and would be fabricated
    /// financial data under a real account.
    /// </summary>
    Task SeedDefaultCategoriesAsync(string userId, CancellationToken ct = default);
}
