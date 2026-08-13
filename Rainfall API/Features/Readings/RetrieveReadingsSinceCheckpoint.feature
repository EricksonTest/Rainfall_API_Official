@epic_RainfallMonitoring @capability_IncrementalReadings
Feature: Retrieve new rainfall readings incrementally
  As a downstream rainfall-data processor
  I want only readings newer than my checkpoint
  So that I can ingest new data without creating duplicates

  @req_RAIN_104 @risk_high @regression
  Scenario: Retrieve readings recorded after a checkpoint
    Given the consumer's checkpoint is "2024-02-20T10:30:00Z"
    And the selected station has readings before and after the checkpoint
    When the consumer requests readings since the checkpoint
    Then every returned reading occurred after the checkpoint
    And every eligible newer reading is returned
    And no older reading is returned

  @req_RAIN_104 @risk_high @boundary
  Scenario: Exclude a reading recorded exactly at the checkpoint
    Given a rainfall reading occurred at "2024-02-20T10:30:00Z"
    And another reading occurred after "2024-02-20T10:30:00Z"
    When the consumer requests readings since "2024-02-20T10:30:00Z"
    Then the reading at the checkpoint is not returned
    And the reading after the checkpoint is returned
