namespace Acme.Thermostat.Tests;

/// <summary>A clock that only moves when a test tells it to.</summary>
public sealed class ManualTimeProvider : TimeProvider
{
  private long _timestamp;
  private DateTimeOffset _utcNow = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

  public override long TimestampFrequency => TimeSpan.TicksPerSecond;

  public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

  public override long GetTimestamp() => _timestamp;

  public override DateTimeOffset GetUtcNow() => _utcNow;

  /// <summary>Lets real time pass: the timestamp and the wall clock move together.</summary>
  public void Advance(TimeSpan elapsed)
  {
    _timestamp += elapsed.Ticks;
    _utcNow += elapsed;
  }

  /// <summary>Changes the wall clock without any time passing.</summary>
  public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow;
}
