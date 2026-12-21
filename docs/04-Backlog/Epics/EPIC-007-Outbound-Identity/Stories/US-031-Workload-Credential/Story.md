# US-031 Use a workload identity without secrets

| Field | Value |
|---|---|
| ID | US-031 |
| Parent Epic | [EPIC-007](../../Epic.md) Outbound identity |
| Phase | P4 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-02 |
| Related specifications | SPEC-AUTH-012 |
| Related SRS requirements | SDK-AUTH-FR-030, SDK-AUTH-FR-031 |
| SDK share of Part A | SS-IAM-FR-006 |
| Depends on | US-007 |
| Blocking questions | OQ-02 |
| Questions with an interim rule | OQ-35 |

## User Story

As a platform engineer, I want one credential without secrets for all SDKs, so that no password has to be stored or rotated.

## Business Context

Other SDKs use this credential, and the Configuration SDK may need it before any setting is read.

## Description

Create the credential from the AKS environment and expose it as the standard Azure type.

## Acceptance Criteria

1. **Given** a pod with AKS Workload Identity and no secret, **when** the service asks for a token, **then** it receives one.
2. **Given** the Messaging SDK, **when** it connects to Service Bus, **then** it uses the credential of the Auth SDK.
3. **Given** a missing environment value, **when** the credential is first used, **then** the error names the missing value.

### Specification criteria to prove

- AC-012-01: A service with no secret in configuration obtains a token for a downstream API.
- AC-012-02: The Messaging SDK authenticates to Service Bus with the credential supplied by the Auth SDK.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-080](Tasks/TASK-080.md) | Compare the Microsoft libraries | Decision |
| [TASK-081](Tasks/TASK-081.md) | Implement the credential | Implementation |
| [TASK-082](Tasks/TASK-082.md) | Prove it in AKS | Security |
