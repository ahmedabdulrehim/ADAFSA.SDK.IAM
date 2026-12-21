# US-001 Close blocking decisions and get access

| Field | Value |
|---|---|
| ID | US-001 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P0 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-001, SPEC-AUTH-002 |
| Related SRS requirements | SDK-AUTH-FR-006, SDK-AUTH-FR-015, SDK-AUTH-NFR-006 |
| SDK share of Part A | SS-IAM-FR-041, SS-IAM-FR-053 |
| Depends on | None |
| Blocking questions | None |
| Questions with an interim rule | OQ-01, OQ-02, OQ-03, OQ-09, OQ-22, OQ-27, OQ-28 |

## User Story

As a solution architect, I want the blocking questions answered and access granted, so that the team does not build on guesses.

## Business Context

The SRS leaves some rules open. Several contracts of other teams were not supplied.

## Description

Send each blocking question to its owner, get the design proposals approved or changed, and request access. Dependent stories wait for the answer or use the interim rule.

## Acceptance Criteria

1. **Given** the Open Questions Register, **when** the decision meeting has taken place, **then** each question with level "Blocks" has an answer, or an owner and a date.
2. **Given** the design proposals DP-01 to DP-31, **when** the architect reviews them, **then** each is approved, changed or rejected in writing.
3. **Given** the access requests, **when** US-001 closes, **then** the repository clones and one package restores from `adafsa-sdk`, or each missing item has a ticket with a date.
4. **Given** both test tenants, **when** tokens are measured, **then** a table of `iat`, `nbf` and `exp` against the real issue time exists for at least ten tokens per kind.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven in writing.
- The registers in `01-Requirements-Analysis` are updated.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-001](Tasks/TASK-001.md) | Get decisions on blocking questions | Decision |
| [TASK-002](Tasks/TASK-002.md) | Approve the design proposals | Decision |
| [TASK-003](Tasks/TASK-003.md) | Request repository, feed and agent access | CI/CD |
| [TASK-004](Tasks/TASK-004.md) | Measure token times in both tenants | Security |
