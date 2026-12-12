namespace Acme.Thermostat;

/// <summary>A room thermostat with a target temperature in degrees Celsius.</summary>
public sealed class Thermostat
{
  /// <summary>The band around the target in which the thermostat holds.</summary>
  public const double Hysteresis = 0.5;

  private const double BoostOffset = 2.0;
  private static readonly TimeSpan BoostDuration = TimeSpan.FromMinutes(30);

  private readonly TimeProvider _timeProvider;
  private long? _boostStartedAt;

  public Thermostat(double targetTemperature = 20.0, TimeProvider? timeProvider = null)
  {
    TargetTemperature = targetTemperature;
    _timeProvider = timeProvider ?? TimeProvider.System;
  }

  public double TargetTemperature { get; private set; }

  // Elapsed time comes from the monotonic timestamp, so changing the wall clock has no effect.
  private bool IsBoostActive =>
    _boostStartedAt is { } startedAt && _timeProvider.GetElapsedTime(startedAt) < BoostDuration;

  /// <summary>Sets the target and ends an active boost, even if the target is unchanged.</summary>
  public void SetTarget(double celsius)
  {
    TargetTemperature = celsius;
    _boostStartedAt = null;
  }

  /// <summary>Raises the effective target by 2 °C for 30 minutes. Pressing again restarts the 30 minutes.</summary>
  public void Boost() => _boostStartedAt = _timeProvider.GetTimestamp();

  /// <summary>
  /// The target that applies at <paramref name="time"/>. A boost is judged by the time that has
  /// elapsed at the moment of the call, not by <paramref name="time"/>.
  /// </summary>
  public double EffectiveTarget(TimeOnly time) =>
    IsBoostActive ? TargetTemperature + BoostOffset : TargetTemperature;

  public HeatingDemand Demand(double currentTemperature, TimeOnly time)
  {
    var target = EffectiveTarget(time);
    if (currentTemperature < target - Hysteresis)
    {
      return HeatingDemand.Heat;
    }

    return currentTemperature > target + Hysteresis ? HeatingDemand.Off : HeatingDemand.Hold;
  }
}
