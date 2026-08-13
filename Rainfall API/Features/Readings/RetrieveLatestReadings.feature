@epic_RainfallMonitoring @capability_LatestReadings
Feature: Retrieve the latest rainfall state
  As an operational dashboard consumer
  I want the latest reading for each rainfall measure
  So that I can display the most current available station state

  @req_RAIN_106 @risk_high @smoke
  Scenario: Retrieve the latest reading for every included rainfall measure
    Given each included rainfall measure has multiple readings
    When the consumer requests the latest rainfall state
    Then exactly one reading is returned for each included measure
    And each returned reading is the newest available for its measure
    And no older reading is substituted for a newer reading
