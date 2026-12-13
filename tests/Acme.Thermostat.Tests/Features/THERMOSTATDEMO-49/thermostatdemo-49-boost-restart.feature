@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Boost restart

  EARS (event-driven): When Boost is pressed during an active boost, the thermostat shall restart the 30 minutes from the new press without adding more heat.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed at 18:00
    And again at 18:20
    When the effective target is checked at 18:25
    Then it is 22 °C

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And Boost pressed at 18:00
    And again at 18:20
    When the effective target is checked at 18:49
    Then it is 22 °C
