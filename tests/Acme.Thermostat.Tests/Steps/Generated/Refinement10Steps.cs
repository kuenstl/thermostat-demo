#pragma warning disable
using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps.Generated;

/// <summary>Step bindings for the Boost scenarios.</summary>
[Binding]
public sealed class Refinement10Steps
{
  private const string Number = @"(-?\d+(?:\.\d+)?)";
  private const string Time = @"(\d{2}:\d{2})";
  private const string Day = "(Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday)";

  /// <summary>Times without a day are on this Monday.</summary>
  private static readonly DateOnly Monday = new(2026, 1, 5);

  private Thermostat _thermostat = new();
  private double _room;
  private double? _effectiveTarget;
  private HeatingDemand? _demand;

  [StepDefinition($@"^a set target of {Number} °C$")]
  public void ASetTargetOf(double celsius) => _thermostat = new Thermostat(celsius);

  [StepDefinition($@"^a set target of {Number} °C, a room temperature of {Number} °C$")]
  public void ASetTargetAndARoomTemperature(double celsius, double room)
  {
    _thermostat = new Thermostat(celsius);
    _room = room;
  }

  [StepDefinition($@"^a set target of {Number} °C, Boost pressed at {Time}$")]
  public void ASetTargetWithBoostPressedAt(double celsius, string time)
  {
    _thermostat = new Thermostat(celsius);
    _thermostat.Boost(At(time));
  }

  [StepDefinition($@"^Boost (?:is )?pressed at {Time}$")]
  [StepDefinition($@"^again at {Time}$")]
  public void BoostPressedAt(string time) => _thermostat.Boost(At(time));

  [StepDefinition($@"^Boost pressed at {Time} on {Day}$")]
  public void BoostPressedOnADayAt(string time, DayOfWeek day) => _thermostat.Boost(At(time, day));

  [StepDefinition($@"^the target (?:is )?set to {Number} °C (?:again )?at \d{{2}}:\d{{2}}$")]
  public void TheTargetIsSetTo(double celsius) => _thermostat.SetTarget(celsius);

  [StepDefinition($@"^the effective target is checked at {Time}$")]
  public void TheEffectiveTargetIsCheckedAt(string time) => _effectiveTarget = _thermostat.EffectiveTargetAt(At(time));

  [StepDefinition($@"^the effective target is checked at {Time} the next day$")]
  public void TheEffectiveTargetIsCheckedTheNextDayAt(string time) =>
    _effectiveTarget = _thermostat.EffectiveTargetAt(At(time).AddDays(1));

  [StepDefinition($@"^the effective target is checked at {Time} on {Day} without any check in between$")]
  public void TheEffectiveTargetIsCheckedOnADayAt(string time, DayOfWeek day) =>
    _effectiveTarget = _thermostat.EffectiveTargetAt(At(time, day));

  [StepDefinition($@"^the heating demand is checked at {Time}$")]
  public void TheHeatingDemandIsCheckedAt(string time) => _demand = _thermostat.DemandAt(_room, At(time));

  [StepDefinition($@"^it is {Number} °C$")]
  public void ItIsTheTemperature(double expected) => Assert.Equal(expected, _effectiveTarget);

  [StepDefinition(@"^it is (Heat|Hold|Off)$")]
  public void ItIsTheDemand(HeatingDemand expected) => Assert.Equal(expected, _demand);

  private static DateTime At(string time) =>
    Monday.ToDateTime(TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture));

  private static DateTime At(string time, DayOfWeek day) =>
    At(time).AddDays(((int)day - (int)DayOfWeek.Monday + 7) % 7);
}