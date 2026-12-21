# US-042 Prove the latency target

| Field | Value |
|---|---|
| ID | US-042 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-32 |
| Related specifications | SPEC-AUTH-003 |
| Related SRS requirements | SDK-AUTH-NFR-001 |
| SDK share of Part A | - |
| Depends on | US-028, US-036 |
| Blocking questions | OQ-32 |
| Questions with an interim rule | None |

## User Story

As a solution architect, I want measured latency of the SDK, so that I know that it does not slow down services.

## Business Context

The target is 2 ms at the 95th percentile. Hardware and load are not defined.

## Description

Measure validation, revocation check and mapping.

## Acceptance Criteria

1. **Given** loaded keys and the agreed load, **when** the measurement runs, **then** the 95th percentile is not above `Auth.Performance.P95Ms`.
2. **Given** three runs with the same method, **when** the reports are compared, **then** the results differ by less than 10 percent.

### Specification criteria to prove

- AC-003-09: At the 95th percentile, validation and mapping add no more than `Auth.Performance.P95Ms`, first key download excluded.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-106](Tasks/TASK-106.md) | Write the measurement | Testing |
| [TASK-107](Tasks/TASK-107.md) | Run it for the release | Testing |
