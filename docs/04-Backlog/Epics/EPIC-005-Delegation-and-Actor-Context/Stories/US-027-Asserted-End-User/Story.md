# US-027 Accept end-users named by TAMM

| Field | Value |
|---|---|
| ID | US-027 |
| Parent Epic | [EPIC-005](../../Epic.md) Delegation and actor context |
| Phase | P5 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-05, OQ-09 |
| Related specifications | SPEC-AUTH-010 |
| Related SRS requirements | SDK-AUTH-FR-015 |
| SDK share of Part A | SS-IAM-FR-041 |
| Depends on | US-014, US-017 |
| Blocking questions | OQ-05, OQ-09 |
| Questions with an interim rule | OQ-27, OQ-28 |

## User Story

As a TAMM service owner, I want UDP to know which person our call is for, so that the person gets the right service.

## Business Context

The SRS defines neither how the person is sent nor how the data is protected. This story must not be released before OQ-09 is answered. The first complete version does not wait for it, because the feature is off by default.

## Description

Build the trust gate and the model. Add the transport after the decision.

## Acceptance Criteria

1. **Given** the default settings, **when** any client sends an assertion, **then** it is refused with 403.
2. **Given** a trusted client, **when** it names a person, **then** the caller stays ExternalSystem and the person is shown separately.
3. **Given** a Non-Verified or missing TAMM level, **when** it is mapped, **then** the level is Basic.

### Specification criteria to prove

- AC-010-01: An assertion from a client not in the trusted list is rejected with 403.
- AC-010-02: With the default configuration, every assertion is rejected.
- AC-010-03: For a trusted client the principal stays ExternalSystem and AssertedUser is separate.
- AC-010-04: A Non-Verified or missing TAMM level gives Basic.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-069](Tasks/TASK-069.md) | Implement trust gate and model | Security |
| [TASK-070](Tasks/TASK-070.md) | Implement the assertion reader | Implementation |
| [TASK-071](Tasks/TASK-071.md) | Test that assertions give no rights | Security |
