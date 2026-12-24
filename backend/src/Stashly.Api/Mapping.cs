using Stashly.Core.Entities;
using Stashly.Core.Services;

namespace Stashly.Api;

public static class Mapping
{
    public static bool TryParseTransactionType(string value, out TransactionType type)
    {
        switch (value.Trim().ToLowerInvariant())
        {
            case "income": type = TransactionType.Income; return true;
            case "expense": type = TransactionType.Expense; return true;
            default: type = default; return false;
        }
    }

    public static string ToWireString(this TransactionType type) => type switch
    {
        TransactionType.Income => "income",
        TransactionType.Expense => "expense",
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };

    public static bool TryParseKind(string? value, out RecurringKind kind)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "manualpayment": kind = RecurringKind.ManualPayment; return true;
            case "debitorder": kind = RecurringKind.DebitOrder; return true;
            case "income": kind = RecurringKind.Income; return true;
            default: kind = default; return false;
        }
    }

    public static string ToWireString(this RecurringKind kind) => kind switch
    {
        RecurringKind.ManualPayment => "manualPayment",
        RecurringKind.DebitOrder => "debitOrder",
        RecurringKind.Income => "income",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static string ToWireString(this BudgetStatus status) => status switch
    {
        BudgetStatus.NoBudget => "noBudget",
        BudgetStatus.Normal => "normal",
        BudgetStatus.NearLimit => "nearLimit",
        BudgetStatus.Over => "over",
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };
}
