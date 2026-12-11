# The energy screen shows the average heating hours per day.
# Ticket ACME-107 (bug, open): with no recorded day the averages are NaN instead of 0 h.
Feature: Usage statistics on the energy screen
  As a home owner
  I want to see how many hours a day the heating ran
  So that I can judge my energy use

  @baseline
  Scenario: The weekly average uses only the last seven days
    Given the heating ran these hours per day: 9, 9, 9, 1, 2, 3, 4, 5, 6, 7
    Then the average of the last week is 4.0 hours

  @baseline
  Scenario: The weekly average uses all days when fewer than seven are recorded
    Given the heating ran these hours per day: 2, 4
    Then the average of the last week is 3.0 hours

  @baseline
  Scenario: The monthly average uses only the last thirty days
    Given the heating ran 10 hours a day for 10 days
    And the heating ran 2 hours a day for 30 days
    Then the average of the last month is 2.0 hours

  @baseline
  Scenario: Averages are rounded to one decimal
    Given the heating ran these hours per day: 1, 1, 2
    Then the average of the last week is 1.3 hours

  # Remove @ignore when you work on ACME-107. The scenarios must fail first.
  @ACME-107 @ignore
  Scenario: With no recorded day the weekly average is zero
    Given no heating hours are recorded
    Then the average of the last week is 0.0 hours

  @ACME-107 @ignore
  Scenario: With no recorded day the monthly average is zero
    Given no heating hours are recorded
    Then the average of the last month is 0.0 hours
