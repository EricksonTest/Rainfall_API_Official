@epic_RainfallMonitoring @capability_ResultManagement
Feature: Limit rainfall measurement results
  As a rainfall-data consumer
  I want to control the amount of data returned
  So that I can process results safely and efficiently

  @req_RAIN_105 @risk_high @smoke
  Scenario Outline: Return the most recent requested number of readings
    Given an operational rainfall station has more than <limit> readings
    When the consumer requests the most recent <limit> readings
    Then exactly <limit> readings are returned
    And the readings are ordered from newest to oldest
    And they are the <limit> most recent eligible readings
    And the applied limit is recorded as <limit> in the response metadata

    Examples:
      | limit |
      |     1 |
      |     5 |
      |   500 |

  @req_RAIN_105 @risk_medium @boundary
  Scenario: Return every available reading when fewer exist than the limit
    Given a rainfall station has exactly 3 eligible readings
    When the consumer requests up to 10 readings
    Then exactly 3 readings are returned
    And every eligible reading is included
    And no reading is duplicated
