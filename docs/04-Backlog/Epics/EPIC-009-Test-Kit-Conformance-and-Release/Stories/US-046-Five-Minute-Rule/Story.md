# US-046 Prove the five-minute rule end to end

| Field | Value |
|---|---|
| ID | US-046 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-14, OQ-37 |
| Related specifications | SPEC-AUTH-011 |
| Related SRS requirements | SDK-AUTH-FR-008 |
| SDK share of Part A | SS-IAM-FR-021, SS-IAM-FR-060, SS-IAM-FR-065 |
| Depends on | US-028, US-029 |
| Blocking questions | OQ-14, OQ-37 |
| Questions with an interim rule | OQ-02, OQ-15, OQ-16 |

## User Story

As a security officer, I want proof that a role change works everywhere within 5 minutes, so that I can trust the rule in an incident.

## Business Context

The SDK controls only its own share. Publisher, messaging and the governance tool belong to other teams.

## Description

Test the whole way from the change in the identity platform to the refusal in two services. Production use needs this proof.

## Acceptance Criteria

1. **Given** a role removed through the Identity Integration API, **when** the old token is sent 5 minutes later, **then** two different services answer 401.
2. **Given** a role removed directly in the tenant, **when** the same test runs, **then** the result fits the answer to OQ-37.

### Specification criteria to prove

- AC-011-01: After a role removal, a token issued before the change is rejected with 401 in every service within 5 minutes.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-116](Tasks/TASK-116.md) | Prepare the test with the IAM team | Testing |
| [TASK-117](Tasks/TASK-117.md) | Run and record the test | Security |
