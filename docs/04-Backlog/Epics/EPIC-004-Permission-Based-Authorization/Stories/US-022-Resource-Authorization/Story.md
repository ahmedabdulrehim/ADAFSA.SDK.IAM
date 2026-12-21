# US-022 Check access to a single resource

| Field | Value |
|---|---|
| ID | US-022 |
| Parent Epic | [EPIC-004](../../Epic.md) Permission-based authorization |
| Phase | P3 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-007 |
| Related SRS requirements | SDK-AUTH-FR-022 |
| SDK share of Part A | - |
| Depends on | US-019 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a service developer, I want to check if the caller may use this one record, so that users cannot open the records of others.

## Business Context

Only the service knows who owns a record. The SDK gives a common way to ask.

## Description

Provide the handler interface and the call from service code.

## Acceptance Criteria

1. **Given** a registered handler, **when** the service asks for a resource, **then** the handler receives principal and resource.
2. **Given** a handler refuses, **when** the service asks, **then** the caller gets 403 `AUTH_FORBIDDEN`.
3. **Given** no handler for the type, **when** the service asks, **then** access is refused and an error is logged.

### Specification criteria to prove

- AC-007-04: A service registers a resource handler and receives the principal and the resource.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-056](Tasks/TASK-056.md) | Implement the handler interface | Implementation |
| [TASK-057](Tasks/TASK-057.md) | Add an ownership example | Documentation |
