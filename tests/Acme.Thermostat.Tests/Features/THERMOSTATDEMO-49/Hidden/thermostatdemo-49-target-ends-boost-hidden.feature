@THERMOSTATDEMO-49
Feature: Boost heating by 2 °C for 30 minutes — Target ends boost

  EARS (event-driven): When a target is set during an active boost, the thermostat shall end the boost, even if the new value equals the current set target.
  People who come home to a cold room get quick extra warmth with one press, without having to turn the target up to 28 °C and remember to turn it back down.

  Scenario: A set target of 20 °C, Boost pressed at 18:00
    Given a set target of 20 °C, Boost pressed at 18:00
    And the target set to 19 °C at 18:10
    When Boost is pressed at 18:20
    And the effective target is checked at 18:45
    Then it is 21 °C
