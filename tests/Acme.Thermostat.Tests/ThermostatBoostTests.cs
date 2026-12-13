namespace Acme.Thermostat.Tests;

public class ThermostatBoostTests
{
  private static readonly DateTime Press = new(2026, 1, 15, 18, 0, 0);

  [Fact]
  public void EffectiveTargetAt_WhenNeverBoosted_ShouldReturnSetTarget()
  {
    var thermostat = new Thermostat(20.0);

    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press));
  }

  [Fact]
  public void EffectiveTargetAt_WhenBoostActiveAtHighTarget_ShouldAddTwoDegrees()
  {
    var thermostat = new Thermostat(28.0);

    thermostat.Boost(Press);

    Assert.Equal(30.0, thermostat.EffectiveTargetAt(Press.AddMinutes(10)));
  }

  [Fact]
  public void EffectiveTargetAt_WhenAtThePressMoment_ShouldBoost()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);

    Assert.Equal(22.0, thermostat.EffectiveTargetAt(Press));
  }

  [Fact]
  public void EffectiveTargetAt_WhenBeforeThePress_ShouldReturnSetTarget()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);

    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press.AddTicks(-1)));
  }

  [Fact]
  public void EffectiveTargetAt_WhenOneTickBeforeThirtyMinutes_ShouldBoost()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);

    Assert.Equal(22.0, thermostat.EffectiveTargetAt(Press.AddMinutes(30).AddTicks(-1)));
  }

  [Fact]
  public void EffectiveTargetAt_WhenThirtyMinutesPassed_ShouldReturnSetTarget()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);

    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press.AddMinutes(30)));
  }

  [Fact]
  public void EffectiveTargetAt_WhenSameTimeNextDay_ShouldReturnSetTarget()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);

    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press.AddDays(1)));
  }

  [Fact]
  public void Boost_WhenPressedDuringBoost_ShouldRestartWithoutStacking()
  {
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(Press);
    thermostat.Boost(Press.AddMinutes(20));

    Assert.Equal(22.0, thermostat.EffectiveTargetAt(Press.AddMinutes(49)));
    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press.AddMinutes(50)));
  }

  [Theory]
  [InlineData(29, 22.0)]
  [InlineData(30, 20.0)]
  public void Boost_WhenPressTimeIsLocal_ShouldMeasureRealTime(int minutesLater, double expected)
  {
    var pressUtc = DateTime.SpecifyKind(Press, DateTimeKind.Utc);
    var thermostat = new Thermostat(20.0);

    thermostat.Boost(pressUtc.ToLocalTime());

    Assert.Equal(expected, thermostat.EffectiveTargetAt(pressUtc.AddMinutes(minutesLater)));
  }

  [Fact]
  public void SetTarget_WhenBoostActive_ShouldEndBoost()
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Press);

    thermostat.SetTarget(23.0);

    Assert.Equal(23.0, thermostat.EffectiveTargetAt(Press.AddMinutes(15)));
  }

  [Fact]
  public void SetTarget_WhenSameValueDuringBoost_ShouldEndBoost()
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Press);

    thermostat.SetTarget(20.0);

    Assert.Equal(20.0, thermostat.EffectiveTargetAt(Press.AddMinutes(15)));
  }

  [Fact]
  public void Boost_WhenPressedAfterTargetWasSet_ShouldBoostAgain()
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Press);
    thermostat.SetTarget(23.0);

    thermostat.Boost(Press.AddMinutes(10));

    Assert.Equal(25.0, thermostat.EffectiveTargetAt(Press.AddMinutes(15)));
  }

  [Theory]
  [InlineData(21.4, HeatingDemand.Heat)]
  [InlineData(21.5, HeatingDemand.Hold)]
  [InlineData(22.5, HeatingDemand.Hold)]
  [InlineData(22.6, HeatingDemand.Off)]
  public void DemandAt_WhenBoostActive_ShouldUseBoostedBand(double room, HeatingDemand expected)
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Press);

    Assert.Equal(expected, thermostat.DemandAt(room, Press.AddMinutes(10)));
  }

  [Fact]
  public void DemandAt_WhenBoostExpired_ShouldUseSetTarget()
  {
    var thermostat = new Thermostat(20.0);
    thermostat.Boost(Press);

    Assert.Equal(HeatingDemand.Off, thermostat.DemandAt(21.0, Press.AddMinutes(30)));
  }
}
