using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Core.Entities;
using Stashly.Infrastructure.Data;
using Stashly.Infrastructure.Services;

namespace Stashly.Api.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories").RequireAuthorization();

        group.MapGet("", async (ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var categories = await db.Categories.Where(c => c.UserId == userId).ToListAsync();
            var budgets = await db.Budgets.Where(b => b.UserId == userId).ToDictionaryAsync(b => b.CategoryId, b => b.Amount);

            var response = categories
                .Select(c => new CategoryResponse(c.Id, c.Name, c.Color, c.Invest, budgets.TryGetValue(c.Id, out var amt) ? amt : null))
                .ToList();
            return Results.Ok(response);
        });

        group.MapPost("", async (CreateCategoryRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                UserId = principal.GetUserId(),
                Name = request.Name.Trim(),
                Color = request.Color,
                Invest = request.Invest,
            };
            db.Categories.Add(category);
            await db.SaveChangesAsync();

            return Results.Created($"/api/categories/{category.Id}", new CategoryResponse(category.Id, category.Name, category.Color, category.Invest, null));
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateCategoryRequest request, ClaimsPrincipal principal, AppDbContext db) =>
        {
            var userId = principal.GetUserId();
            var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (category is null) return Results.NotFound();

            category.Name = request.Name.Trim();
            category.Color = request.Color;
            category.Invest = request.Invest;

            var budget = await db.Budgets.FirstOrDefaultAsync(b => b.CategoryId == id && b.UserId == userId);
            if (request.BudgetAmount is > 0)
            {
                if (budget is null)
                {
                    db.Budgets.Add(new Budget { CategoryId = id, UserId = userId, Amount = request.BudgetAmount.Value });
                }
                else
                {
                    budget.Amount = request.BudgetAmount.Value;
                }
            }
            else if (budget is not null)
            {
                db.Budgets.Remove(budget);
            }

            await db.SaveChangesAsync();
            return Results.Ok(new CategoryResponse(category.Id, category.Name, category.Color, category.Invest, request.BudgetAmount is > 0 ? request.BudgetAmount : null));
        });

        group.MapGet("/{id:guid}/usage", async (Guid id, ClaimsPrincipal principal, ICategoryService categoryService) =>
        {
            var count = await categoryService.GetUsageAsync(id, principal.GetUserId());
            return Results.Ok(new CategoryUsageResponse(count));
        });

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, ICategoryService categoryService) =>
        {
            var deleted = await categoryService.DeleteAsync(id, principal.GetUserId());
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
