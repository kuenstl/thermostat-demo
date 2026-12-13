@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Boost duration

  EARS (event-driven): When Boost is pressed, the thermostat shall keep the boost active from that moment up to, but not including, 30 minutes later.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the effective target is checked at 18:29
    Then it is 22 °C

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the effective target is checked at 18:30
    Then it is 20 °C
