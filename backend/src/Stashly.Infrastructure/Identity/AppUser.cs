using Microsoft.AspNetCore.Identity;

namespace Stashly.Infrastructure.Identity;

public enum CurrencyCode
{
    ZAR,
    USD,
    EUR,
    GBP,
}

public class AppUser : IdentityUser
{
    public CurrencyCode Currency { get; set; } = CurrencyCode.ZAR;

    /// <summary>One of the 4 original theme accent options.</summary>
    public string AccentColor { get; set; } = "#1B7A53";

    /// <summary>"yyyy-MM" — the earliest month this user can navigate to, set once at registration.</summary>
    public string FirstMonth { get; set; } = default!;
}
