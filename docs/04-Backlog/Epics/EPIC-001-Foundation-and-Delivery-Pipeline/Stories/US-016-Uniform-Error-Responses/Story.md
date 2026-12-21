# US-016 Answer refusals from one place

| Field | Value |
|---|---|
| ID | US-016 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P2 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-005 |
| Related SRS requirements | SDK-AUTH-FR-051 |
| SDK share of Part A | - |
| Depends on | US-007, US-035 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03 |

## User Story

As a channel developer, I want stable status and error codes, so that my application can react without reading text.

## Business Context

The envelope schema is in the Common SRS, which was not supplied. The writer does not need it, because the envelope is replaceable.

## Description

Write the only component that sets 401, 403 and 503. It starts with a minimal body of error code and correlation ID.

## Acceptance Criteria

1. **Given** each of the five outcomes, **when** the writer runs, **then** status, code and header fit SPEC-AUTH-005.
2. **Given** any 403, **when** the body is read, **then** it has no permission, policy or role name.

### Specification criteria to prove

- AC-005-03: The 403 body contains no permission, policy or role name.
- AC-005-04: A delegation refusal carries `AUTH_DELEGATION_DENIED`; every other 403 carries `AUTH_FORBIDDEN`.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-041](Tasks/TASK-041.md) | Implement outcome model and writer | Implementation |
| [TASK-042](Tasks/TASK-042.md) | Scan for other places that set refusals | Security |
