using Stashly.Core.Entities;

namespace Stashly.Core.Services;

public interface IRecurringMaterializationService
{
    /// <summary>
    /// Direct port of the original's ensureMonth(): generates one transaction per
    /// recurring rule whose Start is on or before the target month, dated
    /// min(rule.Day, daysInMonth). No-ops (returns empty) if the month was already
    /// seeded or falls outside [firstMonth, currentRealMonth].
    /// </summary>
    IReadOnlyList<Transaction> MaterializeMonth(
        MonthKey month,
        MonthKey firstMonth,
        MonthKey currentRealMonth,
        bool alreadySeeded,
        IReadOnlyList<RecurringRule> rules);
}
