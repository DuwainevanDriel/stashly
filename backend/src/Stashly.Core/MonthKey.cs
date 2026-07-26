namespace Stashly.Core;

/// <summary>
/// A calendar month, formatted on the wire as "yyyy-MM". The original prototype
/// relied on lexicographic string comparison for month ordering; this type makes
/// that comparison (and month arithmetic) explicit and testable instead.
/// </summary>
public readonly struct MonthKey : IComparable<MonthKey>, IEquatable<MonthKey>
{
    public int Year { get; }
    public int Month { get; }

    public MonthKey(int year, int month)
    {
        if (month < 1 || month > 12) throw new ArgumentOutOfRangeException(nameof(month));
        Year = year;
        Month = month;
    }

    public static MonthKey FromDate(DateOnly date) => new(date.Year, date.Month);

    public static MonthKey Parse(string key)
    {
        if (!TryParse(key, out var result)) throw new FormatException($"'{key}' is not a valid yyyy-MM month key.");
        return result;
    }

    public static bool TryParse(string? key, out MonthKey result)
    {
        result = default;
        if (string.IsNullOrEmpty(key)) return false;
        var parts = key.Split('-');
        if (parts.Length != 2) return false;
        if (!int.TryParse(parts[0], out var year) || !int.TryParse(parts[1], out var month)) return false;
        if (month < 1 || month > 12) return false;
        result = new MonthKey(year, month);
        return true;
    }

    public MonthKey Shift(int delta)
    {
        var total = Year * 12 + (Month - 1) + delta;
        var year = FloorDiv(total, 12);
        var month = FloorMod(total, 12) + 1;
        return new MonthKey(year, month);
    }

    public int DaysInMonth() => DateTime.DaysInMonth(Year, Month);

    public int CompareTo(MonthKey other)
    {
        var yearCompare = Year.CompareTo(other.Year);
        return yearCompare != 0 ? yearCompare : Month.CompareTo(other.Month);
    }

    public bool Equals(MonthKey other) => Year == other.Year && Month == other.Month;
    public override bool Equals(object? obj) => obj is MonthKey other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Year, Month);
    public override string ToString() => $"{Year:D4}-{Month:D2}";

    public static bool operator <(MonthKey a, MonthKey b) => a.CompareTo(b) < 0;
    public static bool operator >(MonthKey a, MonthKey b) => a.CompareTo(b) > 0;
    public static bool operator <=(MonthKey a, MonthKey b) => a.CompareTo(b) <= 0;
    public static bool operator >=(MonthKey a, MonthKey b) => a.CompareTo(b) >= 0;
    public static bool operator ==(MonthKey a, MonthKey b) => a.Equals(b);
    public static bool operator !=(MonthKey a, MonthKey b) => !a.Equals(b);

    private static int FloorDiv(int a, int b) => (int)Math.Floor((double)a / b);
    private static int FloorMod(int a, int b) => a - FloorDiv(a, b) * b;
}
