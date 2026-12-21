# US-026 Keep the actor in message handling

| Field | Value |
|---|---|
| ID | US-026 |
| Parent Epic | [EPIC-005](../../Epic.md) Delegation and actor context |
| Phase | P5 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-02, OQ-29 |
| Related specifications | SPEC-AUTH-009 |
| Related SRS requirements | SDK-AUTH-FR-045 |
| SDK share of Part A | - |
| Depends on | US-025 |
| Blocking questions | OQ-02, OQ-29 |
| Questions with an interim rule | None |

## User Story

As an auditor, I want the original actor in events raised by message consumers, so that later steps are not recorded as done by "System".

## Business Context

The Messaging SDK writes the identifiers. The envelope fields are not defined.

## Description

Rebuild the actor context from the message envelope. Never create a principal from it.

## Acceptance Criteria

1. **Given** a request that sends a message, **when** a consumer raises an audit event, **then** the event shows the original actor.
2. **Given** all messages of the test run, **when** they are searched, **then** none contains a token.
3. **Given** a context from a message, **when** code asks for a permission with it, **then** access is refused.

### Specification criteria to prove

- AC-009-04: An audit event raised in a consumer carries the actor of the originating request.
- AC-009-05: No message produced in the test contains a token.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-067](Tasks/TASK-067.md) | Implement the envelope adapter | Implementation |
| [TASK-068](Tasks/TASK-068.md) | Test a message round trip | Testing |
