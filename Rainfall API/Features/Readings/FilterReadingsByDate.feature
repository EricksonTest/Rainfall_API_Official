@epic_RainfallMonitoring @capability_TemporalFiltering
Feature: Retrieve rainfall readings for a calendar date
  As a rainfall-data analyst
  I want readings for a selected calendar date
  So that I can analyze rainfall for that day

  @req_RAIN_103 @risk_high @smoke
  Scenario: Retrieve all station readings from a specified date
    Given a rainfall station has readings before, during, and after 20 February 2024
    When the consumer requests readings for 20 February 2024
    Then every returned reading occurred on 20 February 2024
    And every eligible reading from that date is included
    And no reading from an adjacent date is returned
    And every reading belongs to a measure at the selected station

  @req_RAIN_103 @risk_high @boundary
  Scenario: Separate readings occurring on either side of midnight
    Given a station has readings immediately before and after midnight UTC
    When the consumer requests readings for the later calendar date
    Then the reading at or after midnight is returned
    And the reading before midnight is not returned
