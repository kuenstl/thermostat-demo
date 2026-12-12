using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for HeatingDemand.feature and the Boost feature files (thermostatdemo-16-*.feature).
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class ThermostatSteps
{
  private const string Number = @"(-?\d+(?:\.\d+)?)";
  private const string Time = @"(\d{2}:\d{2})";

  private Thermostat _thermostat = new();
  private HeatingDemand? _demand;

  // Steps that give no time use this one, never the wall clock. A step that gives a time updates it.
  private TimeOnly _time = new(12, 0);

  [Given($@"^a thermostat with a target of {Number} °C$")]
  public void GivenAThermostatWithATargetOf(double celsius) => _thermostat = new Thermostat(celsius);

  [Given($@"^the target is set to {Number} °C(?: again)?$")]
  [When($@"^the target is set to {Number} °C(?: again)?$")]
  public void SetTheTargetTo(double celsius) => _thermostat.SetTarget(celsius);

  [Given(@"^an active boost$")]
  public void GivenAnActiveBoost() => _thermostat.Boost(_time);

  [When(@"^Boost is pressed$")]
  public void WhenBoostIsPressed() => _thermostat.Boost(_time);

  [Given($@"^Boost pressed at {Time}$")]
  [Given($@"^again at {Time}$")]
  public void GivenBoostPressedAt(string time)
  {
    _time = ParseTime(time);
    _thermostat.Boost(_time);
  }

  [When($@"^the time is {Time}$")]
  public void WhenTheTimeIs(string time) => _time = ParseTime(time);

  [When($@"^the room is {Number} °C$")]
  public void WhenTheRoomIs(double room) => _demand = _thermostat.Demand(room, _time);

  [When($@"^the room is {Number} °C at {Time}$")]
  public void WhenTheRoomIsAt(double room, string time)
  {
    _time = ParseTime(time);
    WhenTheRoomIs(room);
  }

  [Then($@"^the thermostat aims at {Number} °C$")]
  public void ThenTheThermostatAimsAt(double expected) => Assert.Equal(expected, _thermostat.EffectiveTarget(_time));

  [Then(@"^the heating demand is (Heat|Hold|Off)$")]
  public void ThenTheHeatingDemandIs(HeatingDemand expected) => Assert.Equal(expected, _demand);

  private static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
}
