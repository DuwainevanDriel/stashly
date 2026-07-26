using Microsoft.EntityFrameworkCore;
using Stashly.Infrastructure.Data;

namespace Stashly.Infrastructure.Services;

public class CategoryService(AppDbContext db) : ICategoryService
{
    public Task<int> GetUsageAsync(Guid categoryId, string userId, CancellationToken ct = default) =>
        db.Transactions.CountAsync(t => t.CategoryId == categoryId && t.UserId == userId, ct);

    public async Task<bool> DeleteAsync(Guid categoryId, string userId, CancellationToken ct = default)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId, ct);
        if (category is null) return false;

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        db.Categories.Remove(category);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }
}
