namespace Acme.Thermostat;

/// <summary>A room thermostat with a target temperature in degrees Celsius.</summary>
public sealed class Thermostat
{
  /// <summary>The band around the target in which the thermostat holds.</summary>
  public const double Hysteresis = 0.5;

  /// <summary>How far above the set target the thermostat aims during a boost.</summary>
  public const double BoostOffset = 2.0;

  private static readonly TimeSpan BoostDuration = TimeSpan.FromMinutes(30);

  private DateTime? _boostPressedAt;

  public Thermostat(double targetTemperature = 20.0)
  {
    TargetTemperature = targetTemperature;
  }

  public double TargetTemperature { get; private set; }

  /// <summary>Sets the target and ends any boost, even if the value is unchanged.</summary>
  public void SetTarget(double celsius)
  {
    TargetTemperature = celsius;
    _boostPressedAt = null;
  }

  /// <summary>
  /// The set target at <paramref name="time"/>. Ignores Boost, which needs a date;
  /// use <see cref="EffectiveTargetAt"/> for that.
  /// </summary>
  public double EffectiveTarget(TimeOnly time) => TargetTemperature;

  /// <summary>
  /// The demand against the set target. Ignores Boost, which needs a date;
  /// use <see cref="DemandAt"/> for that.
  /// </summary>
  public HeatingDemand Demand(double currentTemperature, TimeOnly time) =>
    DemandFor(currentTemperature, EffectiveTarget(time));

  /// <summary>
  /// Boosts the target for 30 minutes from <paramref name="at"/>. A new press restarts the 30 minutes.
  /// Pass UTC or Local times from one clock, here and to the methods that query the boost.
  /// </summary>
  public void Boost(DateTime at) => _boostPressedAt = ToComparableTime(at);

  /// <summary>
  /// The target that applies at <paramref name="at"/>, including an active boost.
  /// Pass UTC or Local times from the same clock as <see cref="Boost"/>.
  /// </summary>
  public double EffectiveTargetAt(DateTime at) =>
    IsBoostActive(ToComparableTime(at)) ? TargetTemperature + BoostOffset : TargetTemperature;

  /// <summary>
  /// The demand against the target that applies at <paramref name="at"/>, including an active boost.
  /// Pass UTC or Local times from the same clock as <see cref="Boost"/>.
  /// </summary>
  public HeatingDemand DemandAt(double currentTemperature, DateTime at) =>
    DemandFor(currentTemperature, EffectiveTargetAt(at));

  private static HeatingDemand DemandFor(double currentTemperature, double target)
  {
    if (currentTemperature < target - Hysteresis)
    {
      return HeatingDemand.Heat;
    }

    return currentTemperature > target + Hysteresis ? HeatingDemand.Off : HeatingDemand.Hold;
  }

  // Local times are compared as UTC, so that a clock change does not stretch or shorten a boost.
  private static DateTime ToComparableTime(DateTime at) =>
    at.Kind == DateTimeKind.Local ? at.ToUniversalTime() : at;

  private bool IsBoostActive(DateTime at) =>
    _boostPressedAt is { } pressedAt && pressedAt <= at && at - pressedAt < BoostDuration;
}
