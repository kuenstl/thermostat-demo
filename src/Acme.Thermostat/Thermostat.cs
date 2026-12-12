namespace Acme.Thermostat;

/// <summary>A room thermostat with a target temperature in degrees Celsius.</summary>
public sealed class Thermostat
{
  /// <summary>The band around the target in which the thermostat holds.</summary>
  public const double Hysteresis = 0.5;

  /// <summary>How far above the target the thermostat aims while a boost is active.</summary>
  public const double BoostOffset = 2.0;

  /// <summary>How long a boost lasts after the last press.</summary>
  public static readonly TimeSpan BoostDuration = TimeSpan.FromMinutes(30);

  private TimeOnly? _boostStart;

  public Thermostat(double targetTemperature = 20.0)
  {
    TargetTemperature = targetTemperature;
  }

  public double TargetTemperature { get; private set; }

  /// <summary>Sets the target and ends an active boost, even if the value does not change.</summary>
  public void SetTarget(double celsius)
  {
    TargetTemperature = celsius;
    _boostStart = null;
  }

  /// <summary>
  /// Aims <see cref="BoostOffset"/> above the target for <see cref="BoostDuration"/> from <paramref name="time"/>.
  /// Pressing again restarts the duration; the offset does not add up.
  /// </summary>
  public void Boost(TimeOnly time)
  {
    _boostStart = time;
  }

  /// <summary>
  /// The target that applies at <paramref name="time"/>.
  /// Ends the boost if it has expired by then, so that it cannot come back at the same time on a later day.
  /// </summary>
  public double EffectiveTarget(TimeOnly time)
  {
    // TimeOnly subtraction wraps around midnight.
    if (_boostStart is { } start && time - start >= BoostDuration)
    {
      _boostStart = null;
    }

    return _boostStart is null ? TargetTemperature : TargetTemperature + BoostOffset;
  }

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
