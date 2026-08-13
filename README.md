# Rainfall API acceptance tests

An intentionally small Reqnroll/NUnit acceptance-test suite for the Environment
Agency flood-monitoring API. It exercises rainfall readings by station, result
limits, sorting and date filters.

## Design

- `Clients` contains the HTTP boundary and returns typed API responses.
- `Models` contains JSON contracts only (one public declaration per file).
- `Pages` provides a page-object-style facade for the rainfall-readings endpoint.
- `Support` holds scenario-scoped state shared through dependency injection.
- `StepDefinitions` translates Gherkin into page-object operations and assertions.

Keeping endpoint details in a page object gives scenarios a readable API while
keeping HTTP and JSON concerns out of the step definitions.

## Run

The tests call the live public API and therefore require internet access.

```bash
dotnet test "Rainfall API.sln"
```
