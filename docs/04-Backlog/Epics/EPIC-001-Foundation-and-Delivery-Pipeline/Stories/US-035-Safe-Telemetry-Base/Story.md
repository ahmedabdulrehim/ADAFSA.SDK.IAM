# US-035 Create safe telemetry from the start

| Field | Value |
|---|---|
| ID | US-035 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-014 |
| Related SRS requirements | SDK-AUTH-SEC-002, SDK-AUTH-FR-060 |
| SDK share of Part A | - |
| Depends on | US-002 |
| Blocking questions | None |
| Questions with an interim rule | OQ-02 |

## User Story

As a security officer, I want telemetry that cannot take a token, so that a careless log line cannot leak access.

## Business Context

All later stories write telemetry. Adding safety afterwards would mean changing all of them.

## Description

Build the facade with fixed methods and no free text or token input.

## Acceptance Criteria

1. **Given** the facade, **when** a developer wants to log a token, **then** there is no method that accepts it.
2. **Given** the source code, **when** it is scanned, **then** no class outside the facade uses `ILogger`, `Meter` or `ActivitySource`.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-091](Tasks/TASK-091.md) | Implement the telemetry facade | Implementation |
| [TASK-092](Tasks/TASK-092.md) | Scan for direct telemetry use | Security |
