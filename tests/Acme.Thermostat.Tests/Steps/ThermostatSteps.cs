using System.Globalization;
using Reqnroll;

namespace Acme.Thermostat.Tests.Steps;

/// <summary>
/// Step bindings for HeatingDemand.feature and the Boost features (thermostatdemo-22-*.feature).
/// Reqnroll creates a new instance per scenario, so the fields are the scenario's state.
/// </summary>
[Binding]
public sealed class ThermostatSteps
{
  private const string Number = @"(-?\d+(?:\.\d+)?)";

  private static readonly TimeOnly Noon = new(12, 0);

  private readonly ManualTimeProvider _clock = new();
  private Thermostat _thermostat;
  private HeatingDemand? _demand;
  private TimeOnly _localTime = Noon;
  private double _roomTemperature;
  private TimeSpan _sinceLastPress;
  private double? _effectiveTarget;
  private double? _firstReading;
  private double? _secondReading;

  public ThermostatSteps() => _thermostat = new Thermostat(timeProvider: _clock);

  [Given($@"^a thermostat with a target of {Number} °C$")]
  public void GivenAThermostatWithATargetOf(double celsius) => _thermostat = new Thermostat(celsius, _clock);

  [Given($@"^the target is set to {Number} °C(?: again)?$")]
  [When($@"^the target is set to {Number} °C(?: again)?$")]
  public void TheTargetIsSetTo(double celsius) => _thermostat.SetTarget(celsius);

  [When($@"^the room is {Number} °C at (\d{{2}}:\d{{2}})$")]
  public void WhenTheRoomIsAt(double room, string time) => _demand = _thermostat.Demand(room, ParseTime(time));

  [Then(@"^the (?:heating )?demand is (?i:(Heat|Hold|Off))$")]
  public void ThenTheHeatingDemandIs(string expected)
  {
    _demand ??= _thermostat.Demand(_roomTemperature, _localTime);

    Assert.Equal(Enum.Parse<HeatingDemand>(expected, ignoreCase: true), _demand);
  }

  [Given($@"^a set target of {Number} °C$")]
  public void GivenASetTargetOf(double celsius) => _thermostat = new Thermostat(celsius, _clock);

  [Given($@"^a set target of {Number} °C, a room temperature of {Number} °C$")]
  public void GivenASetTargetAndARoomTemperature(double target, double room)
  {
    GivenASetTargetOf(target);
    _roomTemperature = room;
  }

  [Given(@"^a local time of (\d{2}:\d{2})$")]
  public void GivenALocalTimeOf(string time)
  {
    _localTime = ParseTime(time);
    var today = _clock.GetUtcNow().Date;
    _clock.SetUtcNow(new DateTimeOffset(today.Add(_localTime.ToTimeSpan()), TimeSpan.Zero));
  }

  [Given(@"^no active boost$")]
  public void GivenNoActiveBoost() => Assert.Equal(_thermostat.TargetTemperature, ReadEffectiveTarget());

  [Given(@"^an active boost$")]
  [Given(@"^Boost pressed once$")]
  public void GivenAnActiveBoost()
  {
    PressBoost();

    ThenABoostStarts();
  }

  [When(@"^Boost is pressed$")]
  [When(@"^Boost is pressed again$")]
  public void PressBoost()
  {
    _thermostat.Boost();
    _sinceLastPress = TimeSpan.Zero;
  }

  [Given(@"^an active boost with heating demand (?i:(Heat|Hold|Off))$")]
  public void GivenAnActiveBoostWithHeatingDemand(string expected)
  {
    GivenAnActiveBoost();

    Assert.Equal(Enum.Parse<HeatingDemand>(expected, ignoreCase: true), _thermostat.Demand(_roomTemperature, _localTime));
  }

  [Given(@"^Boost pressed (\d+) minutes ago$")]
  public void GivenBoostPressedMinutesAgo(int minutes)
  {
    PressBoost();
    AdvanceToSincePress(TimeSpan.FromMinutes(minutes));
  }

  [When(@"^Boost is pressed again (\d+) minutes (\d+) seconds later$")]
  public void WhenBoostIsPressedAgainLater(int minutes, int seconds)
  {
    AdvanceToSincePress(new TimeSpan(0, minutes, seconds));
    PressBoost();
  }

  [When(@"^(\d+) real minutes pass$")]
  public void WhenRealMinutesPass(int minutes)
  {
    AdvanceToSincePress(_sinceLastPress + TimeSpan.FromMinutes(minutes));
    _localTime = _localTime.AddMinutes(minutes);
  }

  [When(@"^(\d+) real minutes have passed since the last Boost press with no further action$")]
  public void WhenRealMinutesHavePassedSinceTheLastPress(int minutes) =>
    AdvanceToSincePress(TimeSpan.FromMinutes(minutes));

  [When(@"^the effective target$")]
  public void WhenTheEffectiveTarget() => _effectiveTarget = ReadEffectiveTarget();

  [When(@"^heating demand are read$")]
  public void WhenHeatingDemandIsRead() => _demand = _thermostat.Demand(_roomTemperature, _localTime);

  [When(@"^the effective target is read (\d+) minutes (\d+) seconds(?: after the press)?$")]
  public void WhenTheEffectiveTargetIsReadAfter(int minutes, int seconds)
  {
    AdvanceToSincePress(new TimeSpan(0, minutes, seconds));
    _firstReading = ReadEffectiveTarget();
  }

  [When(@"^the effective target is read (\d+) minutes after that second press$")]
  public void WhenTheEffectiveTargetIsReadAfterTheSecondPress(int minutes)
  {
    AdvanceToSincePress(TimeSpan.FromMinutes(minutes));
    _effectiveTarget = ReadEffectiveTarget();
  }

  [When(@"^again (\d+) minutes after it$")]
  [When(@"^(\d+) minutes after that second press$")]
  public void WhenReadAgain(int minutes)
  {
    AdvanceToSincePress(TimeSpan.FromMinutes(minutes));
    _secondReading = ReadEffectiveTarget();
  }

  [Then(@"^a boost starts$")]
  public void ThenABoostStarts() => Assert.True(ReadEffectiveTarget() > _thermostat.TargetTemperature);

  [Then(@"^the boost is still active after midnight$")]
  public void ThenTheBoostIsStillActiveAfterMidnight()
  {
    Assert.True(_localTime < new TimeOnly(12, 0), $"Expected a time after midnight, but it is {_localTime}.");
    Assert.True(ReadEffectiveTarget() > _thermostat.TargetTemperature);
  }

  [Then(@"^the boost ends$")]
  public void ThenTheBoostEnds() => Assert.Equal(_thermostat.TargetTemperature, ReadEffectiveTarget());

  [Then($@"^the effective target is {Number} °C$")]
  public void ThenTheEffectiveTargetIs(double expected) => Assert.Equal(expected, ReadEffectiveTarget());

  [Then($@"^the effective target is {Number} °C, not {Number} °C$")]
  public void ThenTheEffectiveTargetIsNot(double expected, double unexpected)
  {
    Assert.NotEqual(unexpected, ReadEffectiveTarget());
    Assert.Equal(expected, ReadEffectiveTarget());
  }

  [Then($@"^the effective target is {Number} °C, the set target is still {Number} °C$")]
  public void ThenTheEffectiveAndSetTargetsAre(double effective, double set)
  {
    Assert.Equal(effective, _effectiveTarget);
    Assert.Equal(set, _thermostat.TargetTemperature);
  }

  [Then($@"^the boost ends, the effective target is {Number} °C$")]
  public void ThenTheBoostEndsWithEffectiveTarget(double expected)
  {
    ThenTheBoostEnds();
    ThenTheEffectiveTargetIs(expected);
  }

  [Then($@"^the set target is still {Number} °C$")]
  public void ThenTheSetTargetIsStill(double expected) => Assert.Equal(expected, _thermostat.TargetTemperature);

  [Then($@"^it is {Number} °C, not {Number} °C, although (\d+) minutes have passed since the first press$")]
  public void ThenItIsNotAlthoughMinutesHavePassed(double expected, double unexpected, int minutes)
  {
    Assert.Equal(TimeSpan.FromMinutes(minutes), _clock.GetElapsedTime(0));
    Assert.NotEqual(unexpected, _effectiveTarget);
    Assert.Equal(expected, _effectiveTarget);
  }

  [Then($@"^it is {Number} °C the first time$")]
  public void ThenItIsTheFirstTime(double expected) => Assert.Equal(expected, _firstReading);

  [Then($@"^{Number} °C the second time$")]
  public void ThenItIsTheSecondTime(double expected) => Assert.Equal(expected, _secondReading);

  private double ReadEffectiveTarget() => _thermostat.EffectiveTarget(_localTime);

  /// <summary>Moves the clock to <paramref name="offset"/> after the last Boost press.</summary>
  private void AdvanceToSincePress(TimeSpan offset)
  {
    _clock.Advance(offset - _sinceLastPress);
    _sinceLastPress = offset;
  }

  private static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
}
