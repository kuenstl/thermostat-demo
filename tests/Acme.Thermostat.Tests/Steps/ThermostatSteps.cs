using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for HeatingDemand.feature and the thermostatdemo-22 Boost features.
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class ThermostatSteps
{
  private const string Number = @"(-?\d+(?:\.\d+)?)";

  private readonly ManualTimeProvider _clock = new();
  private readonly List<double> _readings = [];
  private Thermostat _thermostat = new();
  private HeatingDemand? _demand;
  private double? _room;
  private long _firstPress;
  private long? _lastPress;

  [Given($@"^a thermostat with a target of {Number} °C$")]
  public void GivenAThermostatWithATargetOf(double celsius) => _thermostat = new Thermostat(celsius);

  [Given($@"^the target is set to {Number} °C(?: again)?$")]
  [When($@"^the target is set to {Number} °C(?: again)?$")]
  public void WhenTheTargetIsSetTo(double celsius)
  {
    _thermostat.SetTarget(celsius);
    _demand = null;
  }

  [When($@"^the room is {Number} °C at (\d{{2}}:\d{{2}})$")]
  public void WhenTheRoomIsAt(double room, string time) => _demand = _thermostat.Demand(room, ParseTime(time));

  [Then(@"^(?:the heating demand|the demand) is (Heat|Hold|Off|heat|hold|off)$")]
  public void ThenTheHeatingDemandIs(HeatingDemand expected) => Assert.Equal(expected, _demand ?? ReadDemand());

  [Given($@"^a set target of {Number} °C$")]
  public void GivenASetTargetOf(double celsius) => _thermostat = new Thermostat(celsius, _clock);

  [Given($@"^a set target of {Number} °C, a room temperature of {Number} °C$")]
  public void GivenASetTargetAndARoomTemperature(double celsius, double room)
  {
    GivenASetTargetOf(celsius);
    _room = room;
  }

  [Given(@"^a local time of (\d{2}:\d{2})$")]
  public void GivenALocalTimeOf(string time)
  {
    var today = DateOnly.FromDateTime(_clock.GetUtcNow().DateTime);
    _clock.SetUtcNow(new DateTimeOffset(today.ToDateTime(ParseTime(time)), TimeSpan.Zero));
  }

  [Given(@"^no active boost$")]
  public void GivenNoActiveBoost() => Assert.Equal(_thermostat.TargetTemperature, ReadEffectiveTarget());

  [Given(@"^an active boost$")]
  public void GivenAnActiveBoost()
  {
    PressBoost();
    AssertBoostIsActive();
  }

  [Given(@"^an active boost with heating demand (heat|hold|off)$")]
  public void GivenAnActiveBoostWithHeatingDemand(HeatingDemand expected)
  {
    GivenAnActiveBoost();
    Assert.Equal(expected, ReadDemand());
  }

  [Given(@"^Boost pressed once$")]
  [When(@"^Boost is pressed$")]
  public void PressBoost()
  {
    _thermostat.Boost();
    _lastPress = _clock.GetTimestamp();
  }

  [Given(@"^Boost pressed (\d+) minutes ago$")]
  public void GivenBoostPressedMinutesAgo(int minutes)
  {
    PressBoost();
    _firstPress = _clock.GetTimestamp();
    _clock.Advance(TimeSpan.FromMinutes(minutes));
  }

  [When(@"^Boost is pressed again$")]
  public void WhenBoostIsPressedAgain() => PressBoost();

  [When(@"^Boost is pressed again (\d+) minutes (\d+) seconds later$")]
  public void WhenBoostIsPressedAgainLater(int minutes, int seconds)
  {
    AdvanceToSinceLastPress(Offset(minutes, seconds));
    PressBoost();
  }

  [When(@"^(\d+) real minutes pass$")]
  public void WhenRealMinutesPass(int minutes) => _clock.Advance(TimeSpan.FromMinutes(minutes));

  [When(@"^(\d+) real minutes have passed since the last Boost press with no further action$")]
  public void WhenRealMinutesHavePassedSinceTheLastPress(int minutes) => AdvanceToSinceLastPress(Offset(minutes, 0));

  [When(@"^the effective target$")]
  public void WhenTheEffectiveTarget() => _readings.Add(ReadEffectiveTarget());

  [When(@"^heating demand are read$")]
  public void WhenHeatingDemandIsRead() => _demand = ReadDemand();

  [When(@"^the effective target is read (\d+) minutes (\d+) seconds after the press$")]
  [When(@"^the effective target is read (\d+) minutes (\d+) seconds$")]
  public void WhenTheEffectiveTargetIsReadAt(int minutes, int seconds) => ReadAt(Offset(minutes, seconds));

  [When(@"^the effective target is read (\d+) minutes after that second press$")]
  [When(@"^again (\d+) minutes after it$")]
  [When(@"^(\d+) minutes after that second press$")]
  public void WhenTheEffectiveTargetIsReadAfter(int minutes) => ReadAt(Offset(minutes, 0));

  [Then(@"^a boost starts$")]
  public void ThenABoostStarts() => AssertBoostIsActive();

  [Then(@"^the boost is still active after midnight$")]
  public void ThenTheBoostIsStillActiveAfterMidnight()
  {
    // The scenario starts before midnight, so an hour of 0 means the date has rolled over.
    Assert.Equal(0, _clock.GetLocalNow().Hour);
    AssertBoostIsActive();
  }

  [Then(@"^the boost ends$")]
  public void ThenTheBoostEnds() => Assert.Equal(_thermostat.TargetTemperature, ReadEffectiveTarget());

  [Then($@"^the boost ends, the effective target is {Number} °C$")]
  public void ThenTheBoostEndsWithTheEffectiveTarget(double expected)
  {
    ThenTheBoostEnds();
    ThenTheEffectiveTargetIs(expected);
  }

  [Then($@"^the effective target is {Number} °C$")]
  public void ThenTheEffectiveTargetIs(double expected) => Assert.Equal(expected, ReadEffectiveTarget());

  [Then($@"^the effective target is {Number} °C, not {Number} °C$")]
  public void ThenTheEffectiveTargetIsNot(double expected, double unexpected)
  {
    Assert.NotEqual(unexpected, ReadEffectiveTarget());
    ThenTheEffectiveTargetIs(expected);
  }

  [Then($@"^the effective target is {Number} °C, the set target is still {Number} °C$")]
  public void ThenTheEffectiveAndSetTargetsAre(double effective, double set)
  {
    Assert.Equal(effective, Assert.Single(_readings));
    ThenTheSetTargetIsStill(set);
  }

  [Then($@"^the set target is still {Number} °C$")]
  public void ThenTheSetTargetIsStill(double expected) => Assert.Equal(expected, _thermostat.TargetTemperature);

  [Then($@"^it is {Number} °C the first time$")]
  public void ThenItIsTheFirstTime(double expected) => Assert.Equal(expected, _readings[0]);

  [Then($@"^{Number} °C the second time$")]
  public void ThenItIsTheSecondTime(double expected) => Assert.Equal(expected, _readings[1]);

  [Then($@"^it is {Number} °C, not {Number} °C, although (\d+) minutes have passed since the first press$")]
  public void ThenItIsNotAlthoughMinutesHavePassed(double expected, double unexpected, int minutes)
  {
    Assert.Equal(TimeSpan.FromMinutes(minutes), _clock.GetElapsedTime(_firstPress));
    var reading = Assert.Single(_readings);
    Assert.NotEqual(unexpected, reading);
    Assert.Equal(expected, reading);
  }

  private static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);

  private static TimeSpan Offset(int minutes, int seconds) => new(0, minutes, seconds);

  private TimeOnly LocalTime() => TimeOnly.FromDateTime(_clock.GetLocalNow().DateTime);

  private double ReadEffectiveTarget() => _thermostat.EffectiveTarget(LocalTime());

  private HeatingDemand ReadDemand()
  {
    Assert.NotNull(_room);
    return _thermostat.Demand(_room.Value, LocalTime());
  }

  private void AssertBoostIsActive() => Assert.Equal(_thermostat.TargetTemperature + 2.0, ReadEffectiveTarget());

  /// <summary>Moves the clock to <paramref name="offset"/> after the last Boost press.</summary>
  private void AdvanceToSinceLastPress(TimeSpan offset)
  {
    Assert.NotNull(_lastPress);
    _clock.Advance(offset - _clock.GetElapsedTime(_lastPress.Value));
  }

  private void ReadAt(TimeSpan sinceLastPress)
  {
    AdvanceToSinceLastPress(sinceLastPress);
    _readings.Add(ReadEffectiveTarget());
  }
}
