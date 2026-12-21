# US-025 Show who acted and for whom

| Field | Value |
|---|---|
| ID | US-025 |
| Parent Epic | [EPIC-005](../../Epic.md) Delegation and actor context |
| Phase | P5 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-009 |
| Related SRS requirements | SDK-AUTH-FR-042, SDK-AUTH-FR-043 |
| SDK share of Part A | SS-IAM-FR-064 |
| Depends on | US-023 |
| Blocking questions | None |
| Questions with an interim rule | OQ-02, OQ-05, OQ-28 |

## User Story

As an auditor, I want the real person and the represented party in each record, so that responsibility is clear.

## Business Context

The Audit Trail SDK must not read claims. Customer context rules are partly open (OQ-28).

## Description

Fill Actor, OnBehalfOf and CustomerContext, and provide the interface for audit and messaging.

## Acceptance Criteria

1. **Given** a delegated request, **when** its logs are read, **then** they show Actor and OnBehalfOf.
2. **Given** a customer without acting-for, **when** the principal is read, **then** CustomerContext is Individual.
3. **Given** a delegated approval, **when** the actor context is read, **then** actor, actor type and represented party are filled.

### Specification criteria to prove

- AC-009-01: A delegated request produces logs that show both Actor and OnBehalfOf.
- AC-009-02: CustomerContext is Company only with a verified Establishment context.
- AC-009-03: A delegated approval gives an actor context with actor, actor type and on-behalf-of filled from the principal.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-065](Tasks/TASK-065.md) | Build the actor fields | Implementation |
| [TASK-066](Tasks/TASK-066.md) | Provide the actor context interface | Implementation |
