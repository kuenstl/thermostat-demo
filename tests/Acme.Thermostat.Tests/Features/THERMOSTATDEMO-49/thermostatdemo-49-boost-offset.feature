@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Boost offset

  EARS (state-driven): While a boost is active, the thermostat shall aim exactly 2 °C above the set target, however high the set target is.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the effective target is checked at 18:10
    Then it is 22 °C

  Scenario: A set target of 20 °C, a room temperature of 21 °C
    Given a set target of 20 °C, a room temperature of 21 °C
    And Boost pressed at 18:00
    When the heating demand is checked at 18:10
    Then it is Heat
