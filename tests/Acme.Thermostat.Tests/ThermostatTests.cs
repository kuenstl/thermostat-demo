namespace Acme.Thermostat.Tests;

public class ThermostatTests
{
  private static readonly TimeOnly Noon = new(12, 0);

  [Fact]
  public void SetTarget_WhenCalled_ShouldChangeTheTarget()
  {
    var thermostat = new Thermostat();

    thermostat.SetTarget(21.5);

    Assert.Equal(21.5, thermostat.TargetTemperature);
  }

  [Fact]
  public void Demand_WhenRoomIsColderThanTheBand_ShouldHeat()
  {
    var thermostat = new Thermostat(20.0);

    Assert.Equal(HeatingDemand.Heat, thermostat.Demand(19.0, Noon));
  }

  [Fact]
  public void Demand_WhenRoomIsWithinTheBand_ShouldHold()
  {
    var thermostat = new Thermostat(20.0);

    Assert.Equal(HeatingDemand.Hold, thermostat.Demand(20.3, Noon));
  }

  [Fact]
  public void Demand_WhenRoomIsWarmerThanTheBand_ShouldBeOff()
  {
    var thermostat = new Thermostat(20.0);

    Assert.Equal(HeatingDemand.Off, thermostat.Demand(21.0, Noon));
  }

  [Fact]
  public void Boost_WhenActive_ShouldRaiseEffectiveTargetByTwoDegrees()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Noon);

    Assert.Equal(22.0, thermostat.EffectiveTarget(Noon));
    Assert.Equal(20.0, thermostat.TargetTemperature);
  }

  [Theory]
  [InlineData(29, 22.0)]
  [InlineData(30, 20.0)]
  public void EffectiveTarget_WhenThirtyMinutesHavePassed_ShouldReturnSetTarget(int minute, double expected)
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(new TimeOnly(18, 0));

    Assert.Equal(expected, thermostat.EffectiveTarget(new TimeOnly(18, minute)));
  }

  [Theory]
  [InlineData(49, 22.0)]
  [InlineData(50, 20.0)]
  public void Boost_WhenPressedAgain_ShouldRestartThirtyMinutes(int minute, double expected)
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(new TimeOnly(18, 0));

    thermostat.Boost(new TimeOnly(18, 20));

    Assert.Equal(expected, thermostat.EffectiveTarget(new TimeOnly(18, minute)));
  }

  [Theory]
  [InlineData(14, 22.0)]
  [InlineData(15, 20.0)]
  public void EffectiveTarget_WhenBoostSpansMidnight_ShouldExpireAfterThirtyMinutes(int minute, double expected)
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(new TimeOnly(23, 45));

    Assert.Equal(expected, thermostat.EffectiveTarget(new TimeOnly(0, minute)));
  }

  [Fact]
  public void EffectiveTarget_WhenExpiryWasObserved_ShouldStayAtSetTarget()
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(new TimeOnly(18, 0));
    thermostat.EffectiveTarget(new TimeOnly(18, 30));

    // 18:10 as on the next day: the expired boost must not come back.
    Assert.Equal(20.0, thermostat.EffectiveTarget(new TimeOnly(18, 10)));
  }

  [Theory]
  [InlineData(18.0)]
  [InlineData(20.0)]
  public void SetTarget_WhenBoostIsActive_ShouldEndBoost(double newTarget)
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Noon);

    thermostat.SetTarget(newTarget);

    Assert.Equal(newTarget, thermostat.EffectiveTarget(Noon));
  }
}
