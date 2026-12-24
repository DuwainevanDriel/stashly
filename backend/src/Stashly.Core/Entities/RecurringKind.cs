namespace Stashly.Core.Entities;

/// <summary>Explicit values: persisted as integers, so never reorder.</summary>
public enum RecurringKind
{
    /// <summary>Expense the owner pays by hand each month and ticks off.</summary>
    ManualPayment = 0,

    /// <summary>Expense that is paid automatically.</summary>
    DebitOrder = 1,

    /// <summary>Money received each month (e.g. from the owner's wife).</summary>
    Income = 2,
}

public static class RecurringKindExtensions
{
    public static TransactionType ToTransactionType(this RecurringKind kind) =>
        kind == RecurringKind.Income ? TransactionType.Income : TransactionType.Expense;
}
