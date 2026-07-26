namespace Stashly.Api.Dtos;

public record MeResponse(string Email, string Currency, string AccentColor, string FirstMonth);
public record UpdateMeRequest(string? Currency, string? AccentColor);
