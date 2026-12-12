using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for HeatingDemand.feature.
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class ThermostatSteps
{
    private const string Number = @"(-?\d+(?:\.\d+)?)";

    private Thermostat _thermostat = new();
    private HeatingDemand? _demand;

    [Given($@"^a thermostat with a target of {Number} °C$")]
    public void GivenAThermostatWithATargetOf(double celsius) => _thermostat = new Thermostat(celsius);

    [Given($@"^the target is set to {Number} °C$")]
    public void GivenTheTargetIsSetTo(double celsius) => _thermostat.SetTarget(celsius);

    [When($@"^the room is {Number} °C at (\d{{2}}:\d{{2}})$")]
    public void WhenTheRoomIsAt(double room, string time) => _demand = _thermostat.Demand(room, ParseTime(time));

    [Then(@"^the heating demand is (Heat|Hold|Off)$")]
    public void ThenTheHeatingDemandIs(HeatingDemand expected) => Assert.Equal(expected, _demand);

    private static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
}
