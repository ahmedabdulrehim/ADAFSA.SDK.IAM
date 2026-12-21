# US-020 Use standard requirement types

| Field | Value |
|---|---|
| ID | US-020 |
| Parent Epic | [EPIC-004](../../Epic.md) Permission-based authorization |
| Phase | P3 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-007 |
| Related SRS requirements | SDK-AUTH-FR-027 |
| SDK share of Part A | - |
| Depends on | US-019 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a service developer, I want ready-made requirement types, so that I do not write my own checks.

## Business Context

SRS FR-021 lists the types. Checks run in the process and need no rule engine.

## Description

Implement scope, role, application role and principal type, and prepare the delegation type. US-021 adds the assurance and privileged types, and US-023 completes the delegation type.

## Acceptance Criteria

1. **Given** a permission with each requirement type, **when** a caller lacks the needed value, **then** the caller gets 403.
2. **Given** a user with a role of the right name, **when** an application role is required, **then** the caller gets 403.
3. **Given** the Rule Decision Engine is not available, **when** a request is authorized, **then** the result is the same.

### Specification criteria to prove

- AC-007-06: With the Rule Decision Engine unavailable, authentication and authorization still complete.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-052](Tasks/TASK-052.md) | Implement the requirement types | Implementation |
| [TASK-053](Tasks/TASK-053.md) | Add one example per type to the reference service | Testing |
