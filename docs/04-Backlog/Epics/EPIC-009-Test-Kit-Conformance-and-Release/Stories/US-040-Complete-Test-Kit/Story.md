# US-040 Complete the test kit for service teams

| Field | Value |
|---|---|
| ID | US-040 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-FR-070 |
| SDK share of Part A | - |
| Depends on | US-024, US-028, US-039 |
| Blocking questions | None |
| Questions with an interim rule | OQ-36 |

## User Story

As a service developer, I want every refusal available in my tests, so that I can check how my service reacts.

## Business Context

Fakes for delegation, cache and events were added by earlier stories.

## Description

Close the gaps and make the kit easy to use for other teams.

## Acceptance Criteria

1. **Given** the decision table of SPEC-AUTH-007, **when** a test uses only the kit, **then** each refusal can be created.
2. **Given** the kit's issuer in environment PROD, **when** the service starts, **then** it stops.

### Specification criteria to prove

- AC-015-02: Each refusal of the decision table in SPEC-AUTH-007 can be produced with the kit.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-102](Tasks/TASK-102.md) | Cover every refusal with the kit | Testing |
| [TASK-103](Tasks/TASK-103.md) | Write the test kit guide | Documentation |
