@epic_RainfallMonitoring @capability_ResultManagement
Feature: Page through rainfall readings
  As a bulk-data consumer
  I want to retrieve large result sets in pages
  So that I can process all eligible readings without duplication or loss

  @req_RAIN_109 @risk_medium @regression
  Scenario: Retrieve consecutive pages of an ordered result set
    Given at least 10 rainfall readings are eligible
    When the consumer retrieves two consecutive pages of 5 ordered readings
    Then each page contains 5 readings
    And no reading occurs in both pages
    And the combined pages contain the expected first 10 readings
    And each response records its applied limit and offset
