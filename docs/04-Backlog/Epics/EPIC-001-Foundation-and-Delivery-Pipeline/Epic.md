# EPIC-001 Foundation and delivery pipeline

| Field | Value |
|---|---|
| ID | EPIC-001 |
| Related specifications | SPEC-AUTH-001, SPEC-AUTH-002, SPEC-AUTH-003, SPEC-AUTH-005, SPEC-AUTH-013, SPEC-AUTH-014, SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-FR-006, SDK-AUTH-FR-007, SDK-AUTH-FR-015, SDK-AUTH-FR-035, SDK-AUTH-FR-036, SDK-AUTH-FR-051, SDK-AUTH-FR-060, SDK-AUTH-FR-070, SDK-AUTH-NFR-004, SDK-AUTH-NFR-005, SDK-AUTH-NFR-006, SDK-AUTH-NFR-009, SDK-AUTH-SEC-001, SDK-AUTH-SEC-002, SDK-AUTH-SEC-003, SDK-AUTH-SEC-004, SDK-AUTH-SEC-005 |
| Dependencies | None (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P0, P1, P2 |

## Business Value

The team can build, check and publish the SDK the same way as every other ADAFSA SDK, and an unsafe configuration cannot start.

## Description

Repository, projects, pipeline, quality gates, settings model and start-up checks. It also holds the test issuer, the telemetry facade and the resilience base, because all later epics need them.

## Objectives

- Close the decisions that block design
- Have a green validation-only pipeline run
- Refuse unsafe configuration at start-up

## Scope

SPEC-AUTH-001 except the releases, SPEC-AUTH-002, and the first parts of SPEC-AUTH-013 and SPEC-AUTH-015.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- A validation-only run on `main` passes Build and Scan
- Every rule of SPEC-AUTH-002 section 14 has a passing and a failing test
- Each blocking question has an owner and a date

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-001](Stories/US-001-Decisions-and-Access/Story.md) | Close blocking decisions and get access | P0 | Must | 3 |
| [US-002](Stories/US-002-Repository-and-Solution/Story.md) | Create the repository and solution | P1 | Must | 5 |
| [US-003](Stories/US-003-Pipeline-Entrypoint/Story.md) | Connect the shared pipeline template | P1 | Must | 5 |
| [US-004](Stories/US-004-Dependency-and-API-Gates/Story.md) | Stop unwanted dependencies and API breaks | P1 | Must | 5 |
| [US-005](Stories/US-005-Settings-and-Validation/Story.md) | Read and check the Auth settings | P1 | Must | 5 |
| [US-006](Stories/US-006-Environment-Guard/Story.md) | Refuse test issuers in protected environments | P1 | Must | 3 |
| [US-007](Stories/US-007-Service-Registration/Story.md) | Register the SDK with two calls | P1 | Must | 3 |
| [US-030](Stories/US-030-Resilience-and-Cache-Base/Story.md) | Control remote calls and caches | P2 | Must | Not estimated: blocked by OQ-25 |
| [US-035](Stories/US-035-Safe-Telemetry-Base/Story.md) | Create safe telemetry from the start | P1 | Must | 3 |
| [US-039](Stories/US-039-Test-Issuer/Story.md) | Create test tokens without a real tenant | P2 | Must | 5 |
| [US-016](Stories/US-016-Uniform-Error-Responses/Story.md) | Answer refusals from one place | P2 | Must | 3 |
