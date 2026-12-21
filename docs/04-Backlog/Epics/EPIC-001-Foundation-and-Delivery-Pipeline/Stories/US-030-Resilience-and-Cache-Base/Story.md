# US-030 Control remote calls and caches

| Field | Value |
|---|---|
| ID | US-030 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P2 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-25 |
| Related specifications | SPEC-AUTH-013 |
| Related SRS requirements | SDK-AUTH-FR-035 |
| SDK share of Part A | - |
| Depends on | US-005 |
| Blocking questions | OQ-25 |
| Questions with an interim rule | None |

## User Story

As an operations engineer, I want quick refusals when a dependency is slow, so that one slow system does not stop all others.

## Business Context

Policy values come from the platform and were not supplied. Development uses test values.

## Description

Build one pipeline per dependency and one adapter to the shared cache.

## Acceptance Criteria

1. **Given** a dependency that times out, **when** several requests arrive, **then** the circuit opens and later requests fail at once.
2. **Given** an open circuit, **when** the dependency recovers, **then** requests succeed again without restart.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-078](Tasks/TASK-078.md) | Implement the resilience pipelines | Implementation |
| [TASK-079](Tasks/TASK-079.md) | Implement the cache adapter | Implementation |
