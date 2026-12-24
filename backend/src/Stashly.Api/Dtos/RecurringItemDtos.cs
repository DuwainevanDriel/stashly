namespace Stashly.Api.Dtos;

/// <summary>Kind wire values: "manualPayment" | "debitOrder" | "income". Day is 1-31 (clamped to month length for display).</summary>
public record SaveRecurringItemRequest(string Kind, decimal Amount, string? Note, Guid? CategoryId, int Day);

public record SetPaidRequest(bool Paid);

public record RecurringItemResponse(
    Guid Id,
    string Kind,
    decimal Amount,
    string Note,
    Guid? CategoryId,
    string? CategoryName,
    string? CategoryColor,
    int Day,
    string Start,
    bool? Paid);

public record SectionTotalsResponse(
    decimal ManualPayments,
    decimal ManualPaid,
    decimal ManualUnpaid,
    decimal DebitOrders,
    decimal Income,
    decimal TotalExpenses,
    decimal Net);

public record RecurringItemsResponse(
    string Month,
    Guid? CategoryId,
    List<RecurringItemResponse> ManualPayments,
    List<RecurringItemResponse> DebitOrders,
    List<RecurringItemResponse> Income,
    SectionTotalsResponse Totals);
