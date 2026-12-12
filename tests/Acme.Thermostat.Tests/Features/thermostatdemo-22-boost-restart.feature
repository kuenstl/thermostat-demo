@THERMOSTATDEMO-22
Feature: Boost the thermostat for 30 minutes — Boost restart

  EARS (event-driven): When Boost is pressed during an active boost, the thermostat shall restart the 30 minutes without adding more degrees.
  People coming home to a cold room can warm it up quickly for a while without turning the target up to 28 °C, so they no longer risk forgetting to turn it back down.

  Scenario: A set target of 20 °C
    Given a set target of 20 °C
    And Boost pressed 20 minutes ago
    When Boost is pressed again
    And the effective target is read 25 minutes after that second press
    Then it is 22 °C, not 24 °C, although 45 minutes have passed since the first press

  Scenario: A set target of 20 °C (2)
    Given a set target of 20 °C
    And Boost pressed once
    When Boost is pressed again 29 minutes 59 seconds later
    And the effective target is read 29 minutes 59 seconds
    And 30 minutes after that second press
    Then it is 22 °C the first time
    And 20 °C the second time
