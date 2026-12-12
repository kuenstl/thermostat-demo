@THERMOSTATDEMO-22
Feature: Boost the thermostat for 30 minutes — Set target cancels

  EARS (event-driven): When a target is set during an active boost, the thermostat shall end the boost, even if the target value is unchanged.
  People coming home to a cold room can warm it up quickly for a while without turning the target up to 28 °C, so they no longer risk forgetting to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And an active boost
    When the target is set to 23 °C
    Then the boost ends
    And the effective target is 23 °C, not 25 °C

  Scenario: A set target of 20 °C, a room temperature of 21 °C
    Given a set target of 20 °C, a room temperature of 21 °C
    And an active boost with heating demand heat
    When the target is set to 20 °C again
    Then the boost ends, the effective target is 20 °C
    And the heating demand is off
