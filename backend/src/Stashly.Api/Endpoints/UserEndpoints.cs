using Microsoft.AspNetCore.Identity;
using Stashly.Api.Auth;
using Stashly.Api.Dtos;
using Stashly.Infrastructure.Identity;

namespace Stashly.Api.Endpoints;

public static class UserEndpoints
{
    private static readonly HashSet<string> AllowedAccentColors = ["#1B7A53", "#2E5EAA", "#8A4FBE", "#B4552D"];

    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/me").RequireAuthorization();

        group.MapGet("", async (System.Security.Claims.ClaimsPrincipal principal, UserManager<AppUser> userManager) =>
        {
            var user = await userManager.FindByIdAsync(principal.GetUserId());
            if (user is null) return Results.NotFound();

            return Results.Ok(new MeResponse(user.Email!, user.Currency.ToString(), user.AccentColor, user.FirstMonth));
        });

        group.MapPut("", async (UpdateMeRequest request, System.Security.Claims.ClaimsPrincipal principal, UserManager<AppUser> userManager) =>
        {
            var user = await userManager.FindByIdAsync(principal.GetUserId());
            if (user is null) return Results.NotFound();

            if (request.Currency is not null)
            {
                if (!Enum.TryParse<CurrencyCode>(request.Currency, out var currency))
                    return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid currency code.");
                user.Currency = currency;
            }

            if (request.AccentColor is not null)
            {
                if (!AllowedAccentColors.Contains(request.AccentColor))
                    return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid accent color.");
                user.AccentColor = request.AccentColor;
            }

            await userManager.UpdateAsync(user);
            return Results.NoContent();
        });
    }
}
