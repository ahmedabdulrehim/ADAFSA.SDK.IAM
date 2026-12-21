# US-037 Follow a request across services

| Field | Value |
|---|---|
| ID | US-037 |
| Parent Epic | [EPIC-008](../../Epic.md) Observability |
| Phase | P7 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-014 |
| Related SRS requirements | SDK-AUTH-OBS-001, SDK-AUTH-OBS-002 |
| SDK share of Part A | - |
| Depends on | US-036 |
| Blocking questions | None |
| Questions with an interim rule | OQ-02, OQ-03 |

## User Story

As a support engineer, I want to get from an error message to its trace, so that I can explain a refusal quickly.

## Business Context

The correlation rule of the platform is in the Common SRS (OQ-03).

## Description

Add spans for each step and use one correlation ID everywhere.

## Acceptance Criteria

1. **Given** a delegated request, **when** its trace is opened, **then** it shows validation, authorization and delegation.
2. **Given** a 401, 403 or 503, **when** the response, log and trace are compared, **then** the correlation ID is the same.

### Specification criteria to prove

- AC-014-06: The trace of a delegated request shows spans for validation, authorization and delegation.
- AC-014-07: The correlation ID in 401, 403 and 503 responses equals the one in log and trace.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-096](Tasks/TASK-096.md) | Add the spans | Implementation |
| [TASK-097](Tasks/TASK-097.md) | Test the correlation ID | Testing |
