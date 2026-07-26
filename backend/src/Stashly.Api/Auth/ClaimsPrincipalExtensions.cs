using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Stashly.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The authenticated user's id (JWT "sub" claim) — the security boundary every non-auth endpoint scopes its queries by.</summary>
    public static string GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
        ?? throw new InvalidOperationException("Request is missing the 'sub' claim.");
}
