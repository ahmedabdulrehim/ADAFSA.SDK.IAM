# US-021 Ask for stronger sign-in

| Field | Value |
|---|---|
| ID | US-021 |
| Parent Epic | [EPIC-004](../../Epic.md) Permission-based authorization |
| Phase | P3 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-04 |
| Related specifications | SPEC-AUTH-007 |
| Related SRS requirements | SDK-AUTH-FR-021, SDK-AUTH-FR-025, SDK-AUTH-FR-028 |
| SDK share of Part A | SS-IAM-FR-007, SS-IAM-FR-016 |
| Depends on | US-013, US-020 |
| Blocking questions | OQ-04 |
| Questions with an interim rule | OQ-05, OQ-17, OQ-26, OQ-27 |

## User Story

As a service owner, I want sensitive operations that need a stronger sign-in, so that a stolen basic session is not enough.

## Business Context

FR-025 asks for 403 and FR-028 for a 401 step-up. Both can apply to the same administrator.

## Description

Implement minimum assurance and the privileged requirement. Keep the open choice in the outcome mapper.

## Acceptance Criteria

1. **Given** a user with level Basic, **when** the permission needs Verified, **then** the caller gets 401 with `insufficient_user_authentication` and `acr_values` Verified.
2. **Given** a service below the minimum, **when** it calls, **then** it gets 403.
3. **Given** an administrator with the role but not the level, **when** a privileged operation is called, **then** the caller gets 403, until OQ-04 decides otherwise.

### Specification criteria to prove

- AC-007-03: A UAE PASS user below the configured minimum assurance receives the step-up response.
- AC-007-05: An admin operation called with the admin role but without the required assurance is rejected with 403.
- AC-007-07: A Basic user calling a permission that needs Verified receives 401 with error `insufficient_user_authentication` and `acr_values` Verified.
- AC-007-08: A Service caller below a minimum receives 403.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-054](Tasks/TASK-054.md) | Implement assurance and privileged requirements | Implementation |
| [TASK-055](Tasks/TASK-055.md) | Test the step-up response | Testing |
