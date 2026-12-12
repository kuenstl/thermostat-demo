@THERMOSTATDEMO-16
Feature: Boost button for 30 minutes of extra warmth — Boost raises target

  EARS (state-driven): While a boost is active, the thermostat shall aim 2 °C above the set target.
  People coming home to a cold room get quick extra warmth with one press, without turning the target up to 28 °C and then forgetting to turn it back down.

  Scenario: A thermostat with a target of 20.0 °C
    Given a thermostat with a target of 20.0 °C
    When Boost is pressed
    Then the thermostat aims at 22.0 °C

  Scenario: A thermostat with a target of 20.0 °C (2)
    Given a thermostat with a target of 20.0 °C
    And an active boost
    When the room is 21.4 °C
    Then the heating demand is Heat
