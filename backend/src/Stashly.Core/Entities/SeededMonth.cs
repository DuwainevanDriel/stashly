namespace Stashly.Core.Entities;

/// <summary>Marks that a user's recurring rules have already been materialized into transactions for a given month.</summary>
public class SeededMonth
{
    public string UserId { get; set; } = default!;
    public string Month { get; set; } = default!;
}
