namespace Acme.Thermostat.Tests;

/// <summary>
/// A clock that only moves when a test says so. The timestamp (elapsed time) and the wall clock
/// move independently, so a test can change the wall clock without any time passing.
/// </summary>
public sealed class ManualTimeProvider : TimeProvider
{
  private long _timestamp;
  private DateTimeOffset _utcNow = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

  public override long TimestampFrequency => TimeSpan.TicksPerSecond;

  public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

  public override long GetTimestamp() => _timestamp;

  public override DateTimeOffset GetUtcNow() => _utcNow;

  /// <summary>Lets real time pass: the elapsed time and the wall clock both move.</summary>
  public void Advance(TimeSpan by)
  {
    _timestamp += by.Ticks;
    _utcNow += by;
  }

  /// <summary>Changes the wall clock only, as a user or a time synchronisation would.</summary>
  public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow;
}
