# US-014 Recognise services and external systems

| Field | Value |
|---|---|
| ID | US-014 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-05 |
| Related specifications | SPEC-AUTH-004 |
| Related SRS requirements | SDK-AUTH-FR-012 |
| SDK share of Part A | SS-IAM-FR-005 |
| Depends on | US-012 |
| Blocking questions | OQ-05 |
| Questions with an interim rule | None |

## User Story

As a service developer, I want to know if the caller is a UDP service or an external system, so that I can give them different rights.

## Business Context

Both use client credentials. The SRS gives no rule that tells them apart.

## Description

Classify application tokens with the rule decided in OQ-05. Until then, refuse an unclassified application token (DP-21).

## Acceptance Criteria

1. **Given** a token of a UDP workload, **when** it is mapped, **then** the type is Service.
2. **Given** a token of a registered external client, **when** it is mapped, **then** the type is ExternalSystem.
3. **Given** an application token that matches no rule, **when** it is sent, **then** the caller gets 401.

### Specification criteria to prove

- AC-004-03: A client-credential token of a UDP workload yields Service; one of a registered external client yields ExternalSystem.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-036](Tasks/TASK-036.md) | Implement the classification rule | Implementation |
| [TASK-037](Tasks/TASK-037.md) | Test application callers | Testing |
