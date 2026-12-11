# Baseline behaviour: no open ticket. The thermostat heats below its band,
# holds inside it and switches off above it (hysteresis of 0.5 °C).
@baseline
Feature: Heating demand
  As a home owner
  I want the thermostat to ask the boiler for heat only when the room is too cold
  So that the room stays comfortable without the boiler switching on and off all the time

  Background:
    Given a thermostat with a target of 20.0 °C

  Scenario Outline: The demand follows the room temperature around the band
    When the room is <room> °C at 12:00
    Then the heating demand is <demand>

    Examples:
      | room | demand |
      | 18.0 | Heat   |
      | 19.4 | Heat   |
      | 19.5 | Hold   |
      | 20.0 | Hold   |
      | 20.5 | Hold   |
      | 20.6 | Off    |
      | 23.0 | Off    |

  Scenario: A new target changes the demand
    Given the target is set to 22.0 °C
    When the room is 21.0 °C at 12:00
    Then the heating demand is Heat
