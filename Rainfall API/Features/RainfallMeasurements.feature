Feature: Rainfall readings
  As an API consumer
  I want predictable rainfall readings
  So that downstream weather reports can trust the data

Background:
  Given a rainfall measurement station ID "E7050"

Scenario: The rainfall endpoint is available
  When I request the latest 5 rainfall readings
  Then the request is successful

Scenario: A single reading can be requested
  When I request the latest 1 rainfall readings
  Then at most 1 readings are returned

Scenario: Five readings can be requested
  When I request the latest 5 rainfall readings
  Then at most 5 readings are returned

Scenario: Ten readings can be requested
  When I request the latest 10 rainfall readings
  Then at most 10 readings are returned

Scenario: Twenty-five readings can be requested
  When I request the latest 25 rainfall readings
  Then at most 25 readings are returned

Scenario: The response reports the requested limit
  When I request the latest 10 rainfall readings
  Then the response metadata limit is 10

Scenario: The response identifies its publisher
  When I request the latest 5 rainfall readings
  Then the publisher is the Environment Agency

Scenario: Recent rainfall data is available
  When I request the latest 5 rainfall readings
  Then at least one reading is returned

Scenario: Every reading has a resource identifier
  When I request the latest 5 rainfall readings
  Then every reading has an identifier

Scenario: Every reading has a timestamp
  When I request the latest 5 rainfall readings
  Then every reading has a measurement date

Scenario: Every reading refers to rainfall
  When I request the latest 5 rainfall readings
  Then every reading has a rainfall measure

Scenario: Every reading belongs to the selected station
  When I request the latest 5 rainfall readings
  Then every reading belongs to the requested station

Scenario: Rainfall values are non-negative
  When I request the latest 10 rainfall readings
  Then every reading has a non-negative value

Scenario: Sorted readings are returned newest first
  When I request the latest 10 rainfall readings
  Then the readings are ordered newest first

Scenario: Readings can be filtered to yesterday
  When I request rainfall readings for 1 days ago
  Then the request is successful
  And at least one reading is returned
  And every reading is within the requested dates

Scenario: Readings can be filtered to a recent date range
  When I request rainfall readings from 2 days ago through today
  Then the request is successful
  And at least one reading is returned
  And every reading is within the requested dates
