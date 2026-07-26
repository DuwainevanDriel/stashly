namespace Stashly.Infrastructure.Services;

public interface ICategoryService
{
    /// <summary>Number of transactions currently referencing this category, for the two-tap delete confirmation UI.</summary>
    Task<int> GetUsageAsync(Guid categoryId, string userId, CancellationToken ct = default);

    /// <summary>
    /// Deletes the category. Referencing transactions/recurring rules become
    /// Uncategorised and the category's budget row is removed, via the SetNull/Cascade
    /// foreign-key behavior configured on AppDbContext — not manual row-by-row updates.
    /// Returns false if the category doesn't exist or doesn't belong to the user.
    /// </summary>
    Task<bool> DeleteAsync(Guid categoryId, string userId, CancellationToken ct = default);
}
