# Ticket ACME-101 (story, open): Night mode lowers the target temperature.
#   AC1: Between 22:00 and 06:00 the effective target is 3 °C below the set target
#   AC2: Outside those hours the set target applies
# Remove @ignore when you work on ACME-101. The scenarios must fail first.
@ACME-101 @ignore
Feature: Night mode
  As a home owner
  I want the thermostat to heat less at night
  So that I save energy while I sleep

  Background:
    Given a thermostat with a target of 20.0 °C

  Scenario Outline: At night the effective target is 3 °C below the set target
    Then the effective target at <time> is 17.0 °C

    Examples:
      | time  |
      | 22:00 |
      | 03:30 |
      | 05:59 |

  Scenario Outline: During the day the set target applies
    Then the effective target at <time> is 20.0 °C

    Examples:
      | time  |
      | 06:00 |
      | 12:00 |
      | 21:59 |

  Scenario: At night the thermostat holds a room that would need heat during the day
    When the room is 18.0 °C at 23:00
    Then the heating demand is Off
