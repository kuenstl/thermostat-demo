using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for the Boost feature files.
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class BoostSteps
{
  private const string Number = @"(-?\d+(?:\.\d+)?)";
  private const string Time = @"(\d{2}:\d{2})";

  private static readonly DateOnly Today = new(2026, 1, 15);

  private Thermostat _thermostat = new();
  private double _room;
  private double? _effectiveTarget;
  private HeatingDemand? _demand;

  [Given($@"^a set target of {Number} °C$")]
  public void GivenASetTargetOf(double celsius) => _thermostat = new Thermostat(celsius);

  [Given($@"^a set target of {Number} °C, a room temperature of {Number} °C$")]
  public void GivenASetTargetAndARoomTemperatureOf(double celsius, double room)
  {
    _thermostat = new Thermostat(celsius);
    _room = room;
  }

  [Given($@"^Boost pressed at {Time}$")]
  [Given($@"^again at {Time}$")]
  public void GivenBoostPressedAt(string time) => _thermostat.Boost(At(time));

  [When($@"^the target is set to {Number} °C(?: again)? at \d{{2}}:\d{{2}}$")]
  public void WhenTheTargetIsSetToAt(double celsius) => _thermostat.SetTarget(celsius);

  [When($@"^the effective target is checked at {Time}$")]
  public void WhenTheEffectiveTargetIsCheckedAt(string time) =>
    _effectiveTarget = _thermostat.EffectiveTargetAt(At(time));

  [When($@"^the effective target is checked at {Time} the next day$")]
  public void WhenTheEffectiveTargetIsCheckedTheNextDayAt(string time) =>
    _effectiveTarget = _thermostat.EffectiveTargetAt(At(time).AddDays(1));

  [When($@"^the heating demand is checked at {Time}$")]
  public void WhenTheHeatingDemandIsCheckedAt(string time) => _demand = _thermostat.DemandAt(_room, At(time));

  [Then($@"^it is {Number} °C$")]
  public void ThenItIsDegrees(double expected) => Assert.Equal(expected, _effectiveTarget);

  [Then(@"^it is (Heat|Hold|Off)$")]
  public void ThenItIsTheDemand(HeatingDemand expected) => Assert.Equal(expected, _demand);

  private static DateTime At(string time) =>
    Today.ToDateTime(TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture));
}
