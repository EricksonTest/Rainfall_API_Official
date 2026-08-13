@epic_RainfallMonitoring @capability_StationReadings
Feature: Retrieve rainfall measurements for a station
  As a flood-data consumer
  I want rainfall observations from a selected station
  So that I can assess precipitation at that monitoring location

  @req_RAIN_102 @risk_high @smoke
  Scenario: Retrieve readings from an operational rainfall station
    Given an operational rainfall station has recent readings
    When the consumer requests readings from that station
    Then rainfall readings are returned
    And every reading belongs to a measure at the selected station
    And every reading identifies when the observation occurred
    And every available rainfall value is numeric

  @req_RAIN_102 @risk_high @regression
  Scenario: Do not mix readings from different stations
    Given two rainfall stations reported readings at the same time
    When the consumer requests readings from the first station
    Then every returned reading belongs to the first station
    And no reading belonging to the second station is returned

  @req_RAIN_102 @risk_medium @negative
  Scenario: Request readings from a station that does not exist
    Given no station exists with the requested reference
    When the consumer requests readings from that station
    Then the station is reported as not found
    And no readings belonging to another station are returned

  @req_RAIN_102 @risk_medium @regression
  Scenario: Request readings from a known station with no rainfall measure
    Given a known monitoring station does not measure rainfall
    When the consumer requests readings from that station
    Then no rainfall readings are returned
    And the station is not reported as unknown
