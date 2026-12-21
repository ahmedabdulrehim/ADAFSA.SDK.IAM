# US-028 Reject tokens issued before a revocation event

| Field | Value |
|---|---|
| ID | US-028 |
| Parent Epic | [EPIC-006](../../Epic.md) Token revocation |
| Phase | P6 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-02, OQ-14, OQ-15, OQ-16 |
| Related specifications | SPEC-AUTH-011 |
| Related SRS requirements | SDK-AUTH-FR-008 |
| SDK share of Part A | SS-IAM-FR-021, SS-IAM-FR-060, SS-IAM-FR-065 |
| Depends on | US-012, US-016, US-030 |
| Blocking questions | OQ-02, OQ-14, OQ-15, OQ-16 |
| Questions with an interim rule | OQ-37 |

## User Story

As a security officer, I want role changes to work within minutes, so that a removed administrator cannot continue.

## Business Context

Event content, subject format and the delivery path are open. The storage design is proposal DP-09.

## Description

Store the latest event time per subject and compare it with the issue time of the token.

## Acceptance Criteria

1. **Given** a revocation event for a subject, **when** the old token is sent more than 30 seconds after the shared write, **then** every instance answers 401.
2. **Given** a token issued after the change, **when** it is sent, **then** it is accepted.
3. **Given** a running service, **when** a request arrives, **then** no call to IAM or to the shared cache is made for this check.
4. **Given** `Auth.Revocation.Enabled` is false, **when** the service runs, **then** no consumer is registered and no token is refused for this reason.

### Specification criteria to prove

- AC-011-02: A token issued after the change is accepted and carries the new roles.
- AC-011-03: After IdentityDisabled, existing tokens of the subject are rejected.
- AC-011-05: With `Auth.Revocation.Enabled` false, no consumer is registered, no event is consumed and no token is refused for this reason.
- AC-011-06: No request causes a call to IAM or to the shared cache for this check.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-072](Tasks/TASK-072.md) | Implement the event consumer | Implementation |
| [TASK-073](Tasks/TASK-073.md) | Implement store and background refresh | Implementation |
| [TASK-074](Tasks/TASK-074.md) | Implement the token check | Security |
| [TASK-075](Tasks/TASK-075.md) | Test two instances | Testing |
