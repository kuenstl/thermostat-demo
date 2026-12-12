@THERMOSTATDEMO-22
Feature: Boost the thermostat for 30 minutes — Boost expiry

  EARS (event-driven): When 30 real minutes have passed since the last Boost press, the thermostat shall return the effective target to the set target.
  People coming home to a cold room can warm it up quickly for a while without turning the target up to 28 °C, so they no longer risk forgetting to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And an active boost
    When 45 real minutes have passed since the last Boost press with no further action
    Then the effective target is 20 °C
    And the set target is still 20 °C

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And Boost pressed once
    When the effective target is read 29 minutes 59 seconds after the press
    And again 30 minutes after it
    Then it is 22 °C the first time
    And 20 °C the second time
