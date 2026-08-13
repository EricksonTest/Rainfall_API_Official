# Rainfall API acceptance tests

An ISTQB-aligned Reqnroll/NUnit acceptance suite for the Environment Agency
rainfall API. Scenarios are executable business specifications with explicit
requirement, risk, and execution-suite tags.

## Design

- `Features` contains capability-focused business specifications.
- `StepDefinitions` converts typed Gherkin arguments and delegates workflows.
- `Context` contains state scoped to one scenario.
- `Domain` contains queries, readings, measures, stations, and responses.
- `Drivers` exposes rainfall workflows without protocol details.
- `Clients` owns HTTP, query-string construction, and JSON deserialization.
- `Hooks` registers fresh dependencies for every scenario.
- `Support/TestData` provides deterministic data for pull-request execution.

The deterministic suite uses an in-memory implementation of the same client
contract as the live service. This keeps boundary and selection assertions stable
while still exercising bindings, drivers, typed domain responses, and business
rules. Tests tagged `@live_api` use the public service only when explicitly enabled.

## Run

The default deterministic suite does not require internet access.

```bash
dotnet test "Rainfall API.sln"
```

Run the opt-in live compatibility suite with:

```bash
RUN_LIVE_API=true dotnet test "Rainfall API.sln" --filter TestCategory=live_api
```

## Traceability

Every scenario has `@req_RAIN_nnn`, `@risk_high|medium|low`, and an execution tag
such as `@smoke`, `@regression`, `@boundary`, or `@negative`. The maintained
catalogue is in [`docs/requirement-and-risk-catalogue.md`](docs/requirement-and-risk-catalogue.md).
