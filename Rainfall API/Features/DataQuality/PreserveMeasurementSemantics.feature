@epic_RainfallMonitoring @capability_MeasurementSemantics
Feature: Interpret rainfall measurements
  As a rainfall-data consumer
  I want each value to retain its measurement meaning
  So that I do not misinterpret precipitation totals

  @req_RAIN_113 @risk_high @contract
  Scenario: Describe a tipping-bucket rainfall measure
    Given a tipping-bucket rainfall measure is available
    When the consumer retrieves the full measure description
    Then its parameter is "rainfall"
    And its qualifier is "Tipping Bucket Raingauge"
    And its unit is "mm"
    And its period is 900 seconds
    And its value type is "total"
