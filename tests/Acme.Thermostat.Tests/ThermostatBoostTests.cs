namespace Acme.Thermostat.Tests;

public class ThermostatBoostTests
{
  private static readonly TimeOnly Noon = new(12, 0);

  private readonly ManualTimeProvider _clock = new();

  [Theory]
  [InlineData(20.0, 22.0)]
  [InlineData(18.5, 20.5)]
  [InlineData(-5.0, -3.0)]
  public void Boost_WhenPressed_ShouldRaiseTheEffectiveTargetByTwoDegrees(double setTarget, double boosted)
  {
    var thermostat = new Thermostat(setTarget, _clock);

    thermostat.Boost();

    Assert.Equal(boosted, thermostat.EffectiveTarget(Noon));
    Assert.Equal(setTarget, thermostat.TargetTemperature);
  }

  [Fact]
  public void Boost_WhenTheSetTargetIsTwentyEight_ShouldGiveThirty()
  {
    var thermostat = new Thermostat(28.0, _clock);

    thermostat.Boost();

    Assert.Equal(30.0, thermostat.EffectiveTarget(Noon));
  }

  [Fact]
  public void EffectiveTarget_WhenJustUnderThirtyMinutesHavePassed_ShouldStayBoosted()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();

    _clock.Advance(new TimeSpan(0, 29, 59));

    Assert.Equal(22.0, thermostat.EffectiveTarget(Noon));
  }

  [Fact]
  public void EffectiveTarget_WhenThirtyMinutesHavePassed_ShouldReturnToTheSetTarget()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();

    _clock.Advance(TimeSpan.FromMinutes(30));

    Assert.Equal(20.0, thermostat.EffectiveTarget(Noon));
  }

  [Fact]
  public void Boost_WhenPressedAgain_ShouldRestartWithoutAddingDegrees()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();
    _clock.Advance(TimeSpan.FromMinutes(20));

    thermostat.Boost();
    _clock.Advance(TimeSpan.FromMinutes(25));

    Assert.Equal(22.0, thermostat.EffectiveTarget(Noon));
  }

  [Theory]
  [InlineData(24)]
  [InlineData(-24)]
  public void EffectiveTarget_WhenTheWallClockJumps_ShouldStillExpireAfterThirtyElapsedMinutes(int jumpHours)
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();

    _clock.SetUtcNow(_clock.GetUtcNow().AddHours(jumpHours));
    _clock.Advance(new TimeSpan(0, 29, 59));
    var justBefore = thermostat.EffectiveTarget(Noon);
    _clock.Advance(TimeSpan.FromSeconds(1));
    var atTheEnd = thermostat.EffectiveTarget(Noon);

    Assert.Equal((22.0, 20.0), (justBefore, atTheEnd));
  }

  [Fact]
  public void SetTarget_WhenBoostIsActive_ShouldEndTheBoost()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();

    thermostat.SetTarget(23.0);

    Assert.Equal(23.0, thermostat.EffectiveTarget(Noon));
  }

  [Fact]
  public void SetTarget_WhenTheValueIsUnchangedDuringABoost_ShouldEndTheBoost()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();

    thermostat.SetTarget(20.0);

    Assert.Equal(20.0, thermostat.EffectiveTarget(Noon));
  }

  [Fact]
  public void Boost_WhenPressedAfterSetTargetCancelledIt_ShouldStartAgain()
  {
    var thermostat = new Thermostat(20.0, _clock);
    thermostat.Boost();
    _clock.Advance(TimeSpan.FromMinutes(20));
    thermostat.SetTarget(21.0);
    var cancelled = thermostat.EffectiveTarget(Noon);

    thermostat.Boost();
    _clock.Advance(new TimeSpan(0, 29, 59));

    Assert.Equal((21.0, 23.0), (cancelled, thermostat.EffectiveTarget(Noon)));
  }

  [Fact]
  public void Demand_WhenBoosted_ShouldFollowTheBoostedTarget()
  {
    var thermostat = new Thermostat(20.0, _clock);

    thermostat.Boost();

    Assert.Equal(HeatingDemand.Heat, thermostat.Demand(20.0, Noon));
  }
}
