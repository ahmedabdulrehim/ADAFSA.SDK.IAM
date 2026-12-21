# US-033 Call other services for the user

| Field | Value |
|---|---|
| ID | US-033 |
| Parent Epic | [EPIC-007](../../Epic.md) Outbound identity |
| Phase | P4 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-35 |
| Related specifications | SPEC-AUTH-012 |
| Related SRS requirements | SDK-AUTH-FR-032 |
| SDK share of Part A | SS-IAM-FR-012 |
| Depends on | US-032 |
| Blocking questions | OQ-35 |
| Questions with an interim rule | OQ-13, OQ-20, OQ-21, OQ-39 |

## User Story

As a service developer, I want calls that keep the user's identity, so that the next service can apply the user's rights.

## Business Context

The exchange needs a client registration in each tenant. There is no setting for it yet.

## Description

Exchange the user token for a token of the next audience. Forward it only if set explicitly.

## Acceptance Criteria

1. **Given** a request of a user and a client without a mode, **when** the call is sent, **then** it carries an on-behalf-of token for the next audience.
2. **Given** a client with mode Forward, **when** the call is sent, **then** it carries the user's own token.
3. **Given** background work after the request has ended, **when** it calls in user context, **then** the call fails with the typed exception.

### Specification criteria to prove

- AC-012-03: A user-context client with no mode set attaches an on-behalf-of token for the downstream audience.
- AC-012-04: Forward applies only when set explicitly.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-086](Tasks/TASK-086.md) | Prove the exchange in both tenants | Security |
| [TASK-087](Tasks/TASK-087.md) | Implement on-behalf-of and forward | Implementation |
| [TASK-088](Tasks/TASK-088.md) | Document the outbound modes | Documentation |
