namespace Stashly.Api.Dtos;

public record CreateTransactionRequest(string Type, decimal Amount, string Note, DateOnly Date, Guid? CategoryId, bool RepeatMonthly);
public record CreateTransactionResponse(Guid Id);

public record TransactionResponse(
    Guid Id,
    string Type,
    decimal Amount,
    string Note,
    DateOnly Date,
    Guid? CategoryId,
    string? CategoryName,
    string? CategoryColor,
    Guid? RecurringRuleId,
    bool IsInvestment);
