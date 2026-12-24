namespace Stashly.Core.Entities;

/// <summary>Marks a manual-payment recurring item as paid for one "yyyy-MM" month. Absence of a row means unpaid.</summary>
public class RecurringItemPayment
{
    public Guid RecurringRuleId { get; set; }
    public string Month { get; set; } = default!;
    public DateTime PaidAtUtc { get; set; }
}
