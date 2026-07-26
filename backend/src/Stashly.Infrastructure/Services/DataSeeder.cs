using Stashly.Core.Entities;
using Stashly.Infrastructure.Data;

namespace Stashly.Infrastructure.Services;

public class DataSeeder(AppDbContext db) : IDataSeeder
{
    private static readonly (string Name, string Color, bool Invest)[] DefaultCategories =
    [
        ("Rent", "#B4552D", false),
        ("Groceries", "#5B8C51", false),
        ("Transport", "#3E6FA8", false),
        ("Dining", "#C99339", false),
        ("Entertainment", "#8A5FA8", false),
        ("Utilities", "#3E8F8A", false),
        ("Investments", "#1B7A53", true),
        ("Other", "#8B867A", false),
    ];

    public async Task SeedDefaultCategoriesAsync(string userId, CancellationToken ct = default)
    {
        foreach (var (name, color, invest) in DefaultCategories)
        {
            db.Categories.Add(new Category
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = name,
                Color = color,
                Invest = invest,
            });
        }
        await db.SaveChangesAsync(ct);
    }
}
