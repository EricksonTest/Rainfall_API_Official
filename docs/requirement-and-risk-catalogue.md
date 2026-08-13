# Rainfall requirement and risk catalogue

This catalogue is the traceability source for the executable specifications. A
requirement is considered automated only when its scenario is deterministic,
independent, and asserts the stated business outcome.

| Requirement | Capability | Primary risk | Risk | Current coverage |
|---|---|---|---|---|
| RAIN-101 | Discover rainfall stations | Non-rainfall stations appear in results | Medium | Planned |
| RAIN-102 | Retrieve station readings | Readings from the wrong station are returned | High | Automated |
| RAIN-103 | Filter readings by date | Readings outside the requested date are returned | High | Automated |
| RAIN-104 | Retrieve readings since a timestamp | Duplicate or missed incremental readings | High | Automated |
| RAIN-105 | Limit result volume | Incorrect subset or unsafe response size | High | Partially automated; maximum-limit characterization planned |
| RAIN-106 | Retrieve latest readings | Stale readings are presented as current | High | Automated |
| RAIN-107 | Query a date range | Boundary dates are omitted or expanded | High | Automated |
| RAIN-108 | Interpret rainfall values | Zero rainfall is confused with unavailable data | High | Automated |
| RAIN-109 | Page through results | Records are duplicated or skipped | Medium | Automated |
| RAIN-110 | Negotiate response formats | JSON and CSV express different business data | Medium | Planned |
| RAIN-111 | Respect retention rules | Expired readings are treated as current | Medium | Planned |
| RAIN-112 | Protect station location | API exposes greater precision than permitted | High | Planned |
| RAIN-113 | Preserve observation semantics | Units, period, and value type are incorrect | High | Partially automated; expanded-view contract planned |
| RAIN-114 | Handle invalid requests | Invalid filters produce misleading results | Medium | Partially automated; malformed-input contract tests planned |
| RAIN-115 | Surface service failure | An unavailable service is mistaken for no rainfall | High | Planned |

## Execution policy

- Deterministic scenarios run on every pull request.
- `@smoke`, `@regression`, `@boundary`, and `@negative` support risk-targeted filtering.
- `@live_api @external_dependency` scenarios require `RUN_LIVE_API=true` and run separately.
- Performance, security scanning, and load testing are outside this acceptance suite.

The behavioural rules are based on the official Environment Agency Rainfall API
reference: <https://environment.data.gov.uk/flood-monitoring/doc/rainfall>.
