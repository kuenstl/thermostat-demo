@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Boost expiry

  EARS (unwanted behaviour): If 30 minutes or more have passed since the last Boost press, then the thermostat shall aim at the set target, including at the same time of day on a later day.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the effective target is checked at 18:45
    Then it is 20 °C

  Scenario: A set target of 20 °C, a room temperature of 21 °C
    Given a set target of 20 °C, a room temperature of 21 °C
    And Boost pressed at 18:00
    When the heating demand is checked at 18:30
    Then it is Off

  Scenario: A set target of 20 °C, checked at the same time on the next day
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the effective target is checked at 18:00 the next day
    Then it is 20 °C
