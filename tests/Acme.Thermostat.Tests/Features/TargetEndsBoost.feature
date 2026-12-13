@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Target ends boost

  EARS (event-driven): When a target is set during an active boost, the thermostat shall end the boost, even if the new value equals the current set target.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the target is set to 23 °C at 18:10
    And the effective target is checked at 18:15
    Then it is 23 °C

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And Boost pressed at 18:00
    When the target is set to 20 °C again at 18:10
    And the effective target is checked at 18:15
    Then it is 20 °C
