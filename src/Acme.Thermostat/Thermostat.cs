namespace Acme.Thermostat;

/// <summary>A room thermostat with a target temperature in degrees Celsius.</summary>
public sealed class Thermostat
{
  /// <summary>The band around the target in which the thermostat holds.</summary>
  public const double Hysteresis = 0.5;

  private const double BoostOffset = 2.0;

  private static readonly TimeSpan BoostDuration = TimeSpan.FromMinutes(30);

  private readonly TimeProvider _timeProvider;

  /// <summary>The timestamp of the last Boost press; null before the first press and after setting a target.</summary>
  private long? _boostStarted;

  public Thermostat(double targetTemperature = 20.0, TimeProvider? timeProvider = null)
  {
    TargetTemperature = targetTemperature;
    _timeProvider = timeProvider ?? TimeProvider.System;
  }

  public double TargetTemperature { get; private set; }

  /// <summary>Changes the set target and ends an active boost, even if the value is unchanged.</summary>
  public void SetTarget(double celsius)
  {
    TargetTemperature = celsius;
    _boostStarted = null;
  }

  /// <summary>
  /// Raises the effective target by 2 °C for 30 minutes of elapsed time.
  /// Pressing it again restarts the 30 minutes without adding more degrees.
  /// </summary>
  public void Boost()
  {
    _boostStarted = _timeProvider.GetTimestamp();
  }

  /// <summary>
  /// The target that applies at <paramref name="time"/>.
  /// Whether a boost is active depends on the time elapsed at the moment of the call, not on <paramref name="time"/>.
  /// </summary>
  public double EffectiveTarget(TimeOnly time) => IsBoostActive() ? TargetTemperature + BoostOffset : TargetTemperature;

  public HeatingDemand Demand(double currentTemperature, TimeOnly time)
  {
    var target = EffectiveTarget(time);
    if (currentTemperature < target - Hysteresis)
    {
      return HeatingDemand.Heat;
    }

    return currentTemperature > target + Hysteresis ? HeatingDemand.Off : HeatingDemand.Hold;
  }

  private bool IsBoostActive() =>
    _boostStarted is long started && _timeProvider.GetElapsedTime(started) < BoostDuration;
}
