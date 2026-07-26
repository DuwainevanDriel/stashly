using Microsoft.AspNetCore.Identity;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Infrastructure.Identity;
using Stashly.Infrastructure.Services;

namespace Stashly.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            UserManager<AppUser> userManager,
            IDataSeeder seeder,
            JwtTokenService tokenService) =>
        {
            var user = new AppUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstMonth = DateTime.UtcNow.ToString("yyyy-MM"),
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .GroupBy(e => e.Code)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
                return Results.ValidationProblem(errors);
            }

            await seeder.SeedDefaultCategoriesAsync(user.Id);

            var issued = tokenService.IssueToken(user);
            return Results.Ok(new AuthResponse(issued.AccessToken, issued.ExpiresAtUtc));
        });

        group.MapPost("/login", async (
            LoginRequest request,
            UserManager<AppUser> userManager,
            JwtTokenService tokenService) =>
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.");
            }

            var issued = tokenService.IssueToken(user);
            return Results.Ok(new AuthResponse(issued.AccessToken, issued.ExpiresAtUtc));
        });
    }
}
