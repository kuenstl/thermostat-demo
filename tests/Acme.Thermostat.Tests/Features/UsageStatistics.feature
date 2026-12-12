# The energy screen shows the average heating hours per day.
Feature: Usage statistics on the energy screen
  As a home owner
  I want to see how many hours a day the heating ran
  So that I can judge my energy use

  Scenario: The weekly average uses only the last seven days
    Given the heating ran these hours per day: 9, 9, 9, 1, 2, 3, 4, 5, 6, 7
    Then the average of the last week is 4.0 hours

  Scenario: The weekly average uses all days when fewer than seven are recorded
    Given the heating ran these hours per day: 2, 4
    Then the average of the last week is 3.0 hours

  Scenario: The monthly average uses only the last thirty days
    Given the heating ran 10 hours a day for 10 days
    And the heating ran 2 hours a day for 30 days
    Then the average of the last month is 2.0 hours

  Scenario: Averages are rounded to one decimal
    Given the heating ran these hours per day: 1, 1, 2
    Then the average of the last week is 1.3 hours

