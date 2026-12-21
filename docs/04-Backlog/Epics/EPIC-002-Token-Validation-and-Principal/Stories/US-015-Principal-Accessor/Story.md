# US-015 Read the principal anywhere in the request

| Field | Value |
|---|---|
| ID | US-015 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-004 |
| Related SRS requirements | SDK-AUTH-FR-011 |
| SDK share of Part A | - |
| Depends on | US-012 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a service developer, I want the principal in services and in background work started by the request, so that I do not pass it through every method.

## Business Context

Values that flow with asynchronous code can leak into other requests if handled wrongly.

## Description

Provide the accessor and prove that requests stay separate.

## Acceptance Criteria

1. **Given** a background task started by a request, **when** it reads the principal, **then** it sees the same SubjectId.
2. **Given** two parallel requests of different users, **when** both read the principal several times, **then** each sees only its own user.

### Specification criteria to prove

- AC-004-02: A background task started by a request reads the same SubjectId as the request.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-038](Tasks/TASK-038.md) | Implement the accessor | Implementation |
| [TASK-039](Tasks/TASK-039.md) | Test separation under load | Testing |
| [TASK-040](Tasks/TASK-040.md) | Take a first latency measurement | Testing |
