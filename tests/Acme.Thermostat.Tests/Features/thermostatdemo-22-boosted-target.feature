@THERMOSTATDEMO-22
Feature: Boost the thermostat for 30 minutes — Boosted target

  EARS (state-driven): While a boost is active, the thermostat shall keep the effective target 2 °C above the unchanged set target, even if this exceeds 28 °C.
  People coming home to a cold room can warm it up quickly for a while without turning the target up to 28 °C, so they no longer risk forgetting to turn it back down.

  Scenario: A set target of 20 °C, a room temperature of 20 °C
    Given a set target of 20 °C, a room temperature of 20 °C
    And an active boost
    When the effective target
    And heating demand are read
    Then the effective target is 22 °C, the set target is still 20 °C
    And the demand is heat
