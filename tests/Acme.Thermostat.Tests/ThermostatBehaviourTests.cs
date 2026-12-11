namespace Acme.Thermostat.Tests;

/// <summary>Pins the thermostat's current behaviour at the edges of its hysteresis band.</summary>
public class ThermostatBehaviourTests
{
    private static readonly TimeOnly Noon = new(12, 0);

    [Fact]
    public void Constructor_WhenNoTargetIsGiven_ShouldDefaultToTwentyDegrees()
    {
        Assert.Equal(20.0, new Thermostat().TargetTemperature);
    }

    [Fact]
    public void Constructor_WhenATargetIsGiven_ShouldUseIt()
    {
        Assert.Equal(18.5, new Thermostat(18.5).TargetTemperature);
    }

    [Theory]
    [InlineData(19.5)]
    [InlineData(20.5)]
    public void Demand_WhenRoomIsExactlyAtTheEdgeOfTheBand_ShouldHold(double room)
    {
        var thermostat = new Thermostat(20.0);

        Assert.Equal(HeatingDemand.Hold, thermostat.Demand(room, Noon));
    }

    [Fact]
    public void Demand_WhenTheTargetChanges_ShouldFollowTheNewTarget()
    {
        var thermostat = new Thermostat(20.0);

        thermostat.SetTarget(23.0);

        Assert.Equal(HeatingDemand.Heat, thermostat.Demand(21.0, Noon));
    }

    [Fact]
    public void EffectiveTarget_WhenItIsNoon_ShouldBeTheSetTarget()
    {
        var thermostat = new Thermostat(21.0);

        Assert.Equal(21.0, thermostat.EffectiveTarget(Noon));
    }
}
