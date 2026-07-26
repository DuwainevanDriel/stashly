using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public class RecurringMaterializationService : IRecurringMaterializationService
{
    public IReadOnlyList<Transaction> MaterializeMonth(
        MonthKey month,
        MonthKey firstMonth,
        MonthKey currentRealMonth,
        bool alreadySeeded,
        IReadOnlyList<RecurringRule> rules)
    {
        if (alreadySeeded) return Array.Empty<Transaction>();
        if (month < firstMonth || month > currentRealMonth) return Array.Empty<Transaction>();

        var generated = new List<Transaction>();
        foreach (var rule in rules)
        {
            if (!MonthKey.TryParse(rule.Start, out var start)) continue;
            if (start > month) continue;

            var day = Math.Min(rule.Day, month.DaysInMonth());
            generated.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = rule.UserId,
                Type = rule.Type,
                Amount = rule.Amount,
                Note = rule.Note ?? string.Empty,
                CategoryId = rule.CategoryId,
                Date = new DateOnly(month.Year, month.Month, day),
                RecurringRuleId = rule.Id,
            });
        }
        return generated;
    }
}
