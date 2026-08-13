@epic_RainfallMonitoring @live_api @external_dependency
Feature: Maintain compatibility with the public rainfall service
  As a rainfall-data consumer
  I want the published service contract to remain consumable
  So that deterministic acceptance coverage remains representative

  @req_RAIN_102 @risk_high @smoke
  Scenario: Retrieve recent readings from the public service
    Given the live rainfall station reference is "E7050"
    When the consumer requests the most recent 5 readings
    Then the live rainfall request succeeds
    And no more than 5 readings are returned by the live service
