@THERMOSTATDEMO-22
Feature: Boost the thermostat for 30 minutes — Boost start

  EARS (event-driven): When Boost is pressed, the thermostat shall start a boost that lasts 30 minutes of real elapsed time, regardless of midnight or local clock changes.
  People coming home to a cold room can warm it up quickly for a while without turning the target up to 28 °C, so they no longer risk forgetting to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And no active boost
    When Boost is pressed
    Then a boost starts
    And the effective target is 22 °C

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And a local time of 23:50
    When Boost is pressed
    And 20 real minutes pass
    Then the boost is still active after midnight
    And the effective target is 22 °C
