using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>Step bindings for UsageStatistics.feature.</summary>
[Binding]
public sealed class UsageStatisticsSteps
{
    private const string Number = @"(-?\d+(?:\.\d+)?)";

    private readonly UsageStatistics _statistics = new();

    [Given("^no heating hours are recorded$")]
    public void GivenNoHeatingHoursAreRecorded()
    {
        // A new thermostat: nothing to record.
    }

    [Given(@"^the heating ran these hours per day: (.+)$")]
    public void GivenTheHeatingRanTheseHoursPerDay(string hours)
    {
        foreach (var day in hours.Split(',', StringSplitOptions.TrimEntries))
        {
            _statistics.Record(double.Parse(day, CultureInfo.InvariantCulture));
        }
    }

    [Given($@"^the heating ran {Number} hours a day for (\d+) days$")]
    public void GivenTheHeatingRanHoursADayFor(double hours, int days)
    {
        for (var i = 0; i < days; i++)
        {
            _statistics.Record(hours);
        }
    }

    [Then($@"^the average of the last week is {Number} hours$")]
    public void ThenTheAverageOfTheLastWeekIs(double expected) => Assert.Equal(expected, _statistics.AverageLastWeek());

    [Then($@"^the average of the last month is {Number} hours$")]
    public void ThenTheAverageOfTheLastMonthIs(double expected) => Assert.Equal(expected, _statistics.AverageLastMonth());
}
