using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for HeatingDemand.feature, NightMode.feature and TargetRange.feature.
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class ThermostatSteps
{
    private const string Number = @"(-?\d+(?:\.\d+)?)";

    private Thermostat _thermostat = new();
    private HeatingDemand? _demand;
    private Exception? _rejection;

    [Given($@"^a thermostat with a target of {Number} °C$")]
    public void GivenAThermostatWithATargetOf(double celsius) => _thermostat = new Thermostat(celsius);

    [Given($@"^the target is set to {Number} °C$")]
    public void GivenTheTargetIsSetTo(double celsius) => _thermostat.SetTarget(celsius);

    [When($@"^the room is {Number} °C at (\d{{2}}:\d{{2}})$")]
    public void WhenTheRoomIsAt(double room, string time) => _demand = _thermostat.Demand(room, ParseTime(time));

    [When($@"^I try to set the target to {Number} °C$")]
    public void WhenITryToSetTheTargetTo(double celsius) =>
        _rejection = Record.Exception(() => _thermostat.SetTarget(celsius));

    [Then(@"^the heating demand is (Heat|Hold|Off)$")]
    public void ThenTheHeatingDemandIs(HeatingDemand expected) => Assert.Equal(expected, _demand);

    [Then($@"^the effective target at (\d{{2}}:\d{{2}}) is {Number} °C$")]
    public void ThenTheEffectiveTargetAtIs(string time, double expected) =>
        Assert.Equal(expected, _thermostat.EffectiveTarget(ParseTime(time)), precision: 2);

    [Then("^the target is rejected$")]
    public void ThenTheTargetIsRejected() => Assert.IsType<ArgumentOutOfRangeException>(_rejection);

    [Then("^the target is accepted$")]
    public void ThenTheTargetIsAccepted() => Assert.Null(_rejection);

    [Then($@"^the target is still {Number} °C$")]
    public void ThenTheTargetIsStill(double expected) => Assert.Equal(expected, _thermostat.TargetTemperature, precision: 2);

    private static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
}
