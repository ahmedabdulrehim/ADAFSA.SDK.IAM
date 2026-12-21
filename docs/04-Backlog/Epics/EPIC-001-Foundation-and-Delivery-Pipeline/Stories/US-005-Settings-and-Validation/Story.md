# US-005 Read and check the Auth settings

| Field | Value |
|---|---|
| ID | US-005 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-002, SPEC-AUTH-003 |
| Related SRS requirements | SDK-AUTH-SEC-004 |
| SDK share of Part A | - |
| Depends on | US-002 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a service team, I want clear errors for wrong settings at start-up, so that I do not find mistakes in production.

## Business Context

SRS 14.2 defines about twenty settings with defaults.

## Description

Build the typed settings model and one validator that reports all errors together.

## Acceptance Criteria

1. **Given** a configuration with three mistakes, **when** the service starts, **then** it stops and one message lists all three setting names.
2. **Given** a configuration with only required settings, **when** the service starts, **then** every optional setting has the default of SRS 14.2.
3. **Given** a metadata address without HTTPS, **when** the service starts, **then** it stops and names the issuer.

### Specification criteria to prove

- AC-003-12: A metadata address without HTTPS makes start-up fail.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-014](Tasks/TASK-014.md) | Create the settings model | Implementation |
| [TASK-015](Tasks/TASK-015.md) | Create the settings validator | Implementation |
| [TASK-016](Tasks/TASK-016.md) | Document the settings | Documentation |
