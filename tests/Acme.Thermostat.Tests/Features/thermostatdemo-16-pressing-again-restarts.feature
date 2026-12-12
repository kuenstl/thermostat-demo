@THERMOSTATDEMO-16
Feature: Boost button for 30 minutes of extra warmth — Pressing again restarts

  EARS (event-driven): When Boost is pressed during an active boost, the thermostat shall restart the 30 minutes from that press while still aiming only 2 °C above the set target.
  People coming home to a cold room get quick extra warmth with one press, without turning the target up to 28 °C and then forgetting to turn it back down.

  Scenario: A thermostat with a target of 20.0 °C
    Given a thermostat with a target of 20.0 °C
    And Boost pressed at 18:00
    And again at 18:20
    When the time is 18:49
    Then the thermostat aims at 22.0 °C

  Scenario: A thermostat with a target of 20.0 °C (2)
    Given a thermostat with a target of 20.0 °C
    And Boost pressed at 18:00
    And again at 18:20
    When the time is 18:50
    Then the thermostat aims at 20.0 °C

  Scenario: A thermostat with a target of 20.0 °C (3)
    Given a thermostat with a target of 20.0 °C
    And Boost pressed at 18:00
    And again at 18:29
    When the time is 18:58
    Then the thermostat aims at 22.0 °C
