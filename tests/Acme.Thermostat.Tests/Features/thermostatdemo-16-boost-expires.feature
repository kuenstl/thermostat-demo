@THERMOSTATDEMO-16
Feature: Boost button for 30 minutes of extra warmth — Boost expires

  EARS (event-driven): When 30 minutes have passed since Boost was last pressed, the thermostat shall end the boost and aim at the set target again.
  People coming home to a cold room get quick extra warmth with one press, without turning the target up to 28 °C and then forgetting to turn it back down.

  Scenario: A thermostat with a target of 20.0 °C
    Given a thermostat with a target of 20.0 °C
    And Boost pressed at 18:00
    When the time is 18:29
    Then the thermostat aims at 22.0 °C

  Scenario: A thermostat with a target of 20.0 °C (2)
    Given a thermostat with a target of 20.0 °C
    And Boost pressed at 18:00
    When the time is 18:30
    Then the thermostat aims at 20.0 °C
