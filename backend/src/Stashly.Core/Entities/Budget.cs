namespace Stashly.Core.Entities;

/// <summary>One row per category that has a monthly budget set; absence of a row means no budget.</summary>
public class Budget
{
    public Guid CategoryId { get; set; }
    public string UserId { get; set; } = default!;
    public decimal Amount { get; set; }
}
