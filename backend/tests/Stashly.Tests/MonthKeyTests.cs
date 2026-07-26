using Stashly.Core;

namespace Stashly.Tests;

public class MonthKeyTests
{
    [Fact]
    public void Shift_AcrossYearBoundary_RollsYearForward()
    {
        var dec = new MonthKey(2026, 12);
        var jan = dec.Shift(1);
        Assert.Equal(new MonthKey(2027, 1), jan);
    }

    [Fact]
    public void Shift_AcrossYearBoundary_Backward_RollsYearBack()
    {
        var jan = new MonthKey(2026, 1);
        var dec = jan.Shift(-1);
        Assert.Equal(new MonthKey(2025, 12), dec);
    }

    [Theory]
    [InlineData(2026, 1, 31)]
    [InlineData(2026, 2, 28)]
    [InlineData(2024, 2, 29)] // leap year
    [InlineData(2026, 4, 30)]
    public void DaysInMonth_ReturnsCorrectCount(int year, int month, int expectedDays)
    {
        var key = new MonthKey(year, month);
        Assert.Equal(expectedDays, key.DaysInMonth());
    }

    [Fact]
    public void Comparison_MatchesChronologicalOrder()
    {
        var jan2026 = new MonthKey(2026, 1);
        var jan2026Copy = new MonthKey(2026, 1);
        var dec2025 = new MonthKey(2025, 12);
        var feb2026 = new MonthKey(2026, 2);

        Assert.True(dec2025 < jan2026);
        Assert.True(jan2026 < feb2026);
        Assert.True(feb2026 > jan2026);
        Assert.True(jan2026 >= jan2026Copy);
        Assert.True(jan2026 <= jan2026Copy);
    }

    [Fact]
    public void ToString_FormatsAsYyyyMm()
    {
        Assert.Equal("2026-07", new MonthKey(2026, 7).ToString());
    }

    [Fact]
    public void Parse_RoundTripsWithToString()
    {
        var key = new MonthKey(2026, 7);
        Assert.Equal(key, MonthKey.Parse(key.ToString()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-month")]
    [InlineData("2026-13")]
    [InlineData("2026")]
    public void TryParse_RejectsInvalidInput(string input)
    {
        Assert.False(MonthKey.TryParse(input, out _));
    }
}
