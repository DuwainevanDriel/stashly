namespace Stashly.Core.Entities;

public class RecurringRule
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;
    public TransactionType Type { get; set; }

    /// <summary>Source of truth for the item section; Type is kept in sync (Income kind => Income, otherwise Expense).</summary>
    public RecurringKind Kind { get; set; } = RecurringKind.DebitOrder;
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public Guid? CategoryId { get; set; }

    /// <summary>Day of month (1-31) this rule recurs on; clamped to the target month's actual day count at materialization time.</summary>
    public int Day { get; set; }

    /// <summary>The "yyyy-MM" month this rule began — no transactions are materialized for months before this.</summary>
    public string Start { get; set; } = default!;
}
