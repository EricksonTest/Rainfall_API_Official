@epic_RainfallMonitoring @capability_TemporalFiltering
Feature: Retrieve rainfall readings over a date range
  As a rainfall-data analyst
  I want readings over a selected date range
  So that I can compare rainfall across consecutive days

  @req_RAIN_107 @risk_high @regression
  Scenario: Retrieve readings within a multi-day range
    Given a station has readings before, within, and after 5 to 7 February 2024
    When the consumer requests readings from 5 February through 7 February 2024
    Then every returned reading is within the requested range
    And every eligible reading is included
    And readings outside the range are excluded

  @req_RAIN_107 @risk_high @boundary
  Scenario: Include readings on both range boundary dates
    Given a station has readings before, within, and after 5 to 7 February 2024
    When the consumer requests readings from 5 February through 7 February 2024
    Then eligible readings on the start date are returned
    And eligible readings on the end date are returned

  @req_RAIN_107 @req_RAIN_114 @risk_medium @negative
  Scenario: Reject a range whose end precedes its start
    Given an operational rainfall station has recent readings
    When the consumer requests readings with an end date before the start date
    Then the invalid range is reported according to the API contract
    And no misleading rainfall result is returned
