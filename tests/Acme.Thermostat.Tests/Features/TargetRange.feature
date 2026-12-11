# Ticket ACME-102 (story, open): Reject target temperatures outside the safe range.
#   AC1: A target below 5 °C or above 30 °C is rejected
#   AC2: A rejected target leaves the current target unchanged
# "Rejected" means SetTarget throws ArgumentOutOfRangeException.
# Remove @ignore when you work on ACME-102. The scenarios must fail first.
@ACME-102 @ignore
Feature: Safe target range
  As a home owner
  I want the thermostat to refuse unsafe targets
  So that neither the heating system nor the room is damaged

  Background:
    Given a thermostat with a target of 20.0 °C

  Scenario Outline: A target outside 5 °C to 30 °C is rejected and the target stays
    When I try to set the target to <target> °C
    Then the target is rejected
    And the target is still 20.0 °C

    Examples:
      | target |
      | 4.9    |
      | -10.0  |
      | 30.1   |
      | 45.0   |

  Scenario Outline: A target at the edge of the safe range is accepted
    When I try to set the target to <target> °C
    Then the target is accepted
    And the target is still <target> °C

    Examples:
      | target |
      | 5.0    |
      | 30.0   |
