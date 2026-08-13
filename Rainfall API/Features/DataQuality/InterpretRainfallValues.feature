@epic_RainfallMonitoring @capability_DataQuality
Feature: Distinguish dry periods from unavailable rainfall data
  As a rainfall-data analyst
  I want zero and unavailable readings represented differently
  So that missing sensor data is not interpreted as dry weather

  @req_RAIN_108 @risk_high @regression
  Scenario: Represent a dry observation as zero rainfall
    Given a station recorded no rainfall during an observation period
    When the consumer retrieves that observation
    Then the reading has a numeric value of 0
    And the reading is not omitted
    And the value is not reported as unavailable

  @req_RAIN_108 @risk_high @data_quality
  Scenario: Represent an unavailable value without converting it to zero
    Given a rainfall observation has a non-numeric unavailable value
    When the consumer retrieves the observation as JSON
    Then its value is omitted according to the API contract
    And it is not represented as 0
    And other valid observations remain usable
