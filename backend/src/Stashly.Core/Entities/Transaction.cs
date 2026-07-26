namespace Stashly.Core.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;
    public TransactionType Type { get; set; }

    /// <summary>Always positive; the sign is derived from Type at display time.</summary>
    public decimal Amount { get; set; }

    public string Note { get; set; } = default!;
    public Guid? CategoryId { get; set; }
    public DateOnly Date { get; set; }

    /// <summary>Set if this transaction was generated from (or is the origin of) a recurring rule.</summary>
    public Guid? RecurringRuleId { get; set; }
}
