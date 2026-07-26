using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Stashly.Infrastructure.Identity;

namespace Stashly.Api.Auth;

public record IssuedToken(string AccessToken, DateTime ExpiresAtUtc);

public class JwtTokenService(IOptions<JwtOptions> options)
{
    private static readonly TimeSpan Expiry = TimeSpan.FromDays(7);

    public IssuedToken IssueToken(AppUser user)
    {
        var opts = options.Value;
        var expiresAtUtc = DateTime.UtcNow.Add(Expiry);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: opts.Issuer,
            audience: opts.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: creds);

        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
