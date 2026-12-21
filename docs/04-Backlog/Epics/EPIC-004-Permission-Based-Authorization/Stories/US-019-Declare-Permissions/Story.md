# US-019 Declare permissions and protect endpoints

| Field | Value |
|---|---|
| ID | US-019 |
| Parent Epic | [EPIC-004](../../Epic.md) Permission-based authorization |
| Phase | P3 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-007 |
| Related SRS requirements | SDK-AUTH-FR-020 |
| SDK share of Part A | - |
| Depends on | US-017 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a service developer, I want to protect an endpoint with a permission name, so that roles stay out of my endpoint code.

## Business Context

A spelling mistake in a permission name must not create an open or a dead endpoint.

## Description

Create registry, markers, policy provider and the evaluation in the fixed order.

## Acceptance Criteria

1. **Given** an endpoint with a permission, **when** a caller does not meet it, **then** the caller gets 403 with `AUTH_FORBIDDEN`.
2. **Given** an endpoint that names an undeclared permission, **when** the service starts, **then** it stops and names endpoint and permission.
3. **Given** two declarations with the same name, **when** the service starts, **then** it stops.

### Specification criteria to prove

- AC-007-01: An endpoint marked with a permission rejects a caller who does not meet its requirements with 403.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-049](Tasks/TASK-049.md) | Implement the permission registry | Implementation |
| [TASK-050](Tasks/TASK-050.md) | Implement markers and evaluation | Implementation |
| [TASK-051](Tasks/TASK-051.md) | Test the decision order | Testing |
