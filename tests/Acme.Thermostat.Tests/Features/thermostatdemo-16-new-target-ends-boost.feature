@THERMOSTATDEMO-16
Feature: Boost button for 30 minutes of extra warmth — New target ends boost

  EARS (event-driven): When a target temperature is set during an active boost, the thermostat shall end the boost and aim at that target.
  People coming home to a cold room get quick extra warmth with one press, without turning the target up to 28 °C and then forgetting to turn it back down.

  Scenario: A thermostat with a target of 20.0 °C
    Given a thermostat with a target of 20.0 °C
    And an active boost
    When the target is set to 18.0 °C
    Then the thermostat aims at 18.0 °C

  Scenario: A thermostat with a target of 20.0 °C (2)
    Given a thermostat with a target of 20.0 °C
    And an active boost
    When the target is set to 20.0 °C again
    Then the thermostat aims at 20.0 °C
