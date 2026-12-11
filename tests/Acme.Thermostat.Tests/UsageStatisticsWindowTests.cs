namespace Acme.Thermostat.Tests;

/// <summary>Pins the averaging windows of the energy screen (last 7 and last 30 days).</summary>
public class UsageStatisticsWindowTests
{
    [Fact]
    public void Record_WhenCalled_ShouldAppendTheDay()
    {
        var statistics = new UsageStatistics();

        statistics.Record(3.5);
        statistics.Record(1.0);

        Assert.Equal([3.5, 1.0], statistics.HoursPerDay);
    }

    [Fact]
    public void AverageLastWeek_WhenFewerThanSevenDaysAreRecorded_ShouldAverageAllDays()
    {
        var statistics = Recorded(2.0, 4.0, 6.0);

        Assert.Equal(4.0, statistics.AverageLastWeek());
    }

    [Fact]
    public void AverageLastWeek_WhenTheAverageHasManyDecimals_ShouldRoundToOneDecimal()
    {
        var statistics = Recorded(1.0, 1.0, 2.0);

        Assert.Equal(1.3, statistics.AverageLastWeek());
    }

    [Fact]
    public void AverageLastMonth_WhenFortyDaysAreRecorded_ShouldAverageTheLastThirty()
    {
        var statistics = Recorded([.. Enumerable.Repeat(10.0, 10), .. Enumerable.Repeat(2.0, 30)]);

        Assert.Equal(2.0, statistics.AverageLastMonth());
    }

    [Fact]
    public void AverageLastMonth_WhenFewerThanThirtyDaysAreRecorded_ShouldAverageAllDays()
    {
        var statistics = Recorded(1.0, 2.0, 3.0, 4.0);

        Assert.Equal(2.5, statistics.AverageLastMonth());
    }

    private static UsageStatistics Recorded(params double[] hours)
    {
        var statistics = new UsageStatistics();
        foreach (var day in hours)
        {
            statistics.Record(day);
        }

        return statistics;
    }
}
