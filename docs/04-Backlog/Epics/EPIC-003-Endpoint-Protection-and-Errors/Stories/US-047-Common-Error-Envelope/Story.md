# US-047 Use the common error envelope

| Field | Value |
|---|---|
| ID | US-047 |
| Parent Epic | [EPIC-003](../../Epic.md) Endpoint protection and error responses |
| Phase | P3 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-03 |
| Related specifications | SPEC-AUTH-005 |
| Related SRS requirements | SDK-AUTH-FR-050, SDK-AUTH-FR-051, SDK-AUTH-FR-052 |
| SDK share of Part A | - |
| Depends on | US-011, US-016, US-017 |
| Blocking questions | OQ-03 |
| Questions with an interim rule | OQ-30 |

## User Story

As a channel developer, I want the same error format as in all UDP services, so that I need only one error handler.

## Business Context

This story waits for the schema. All other stories work with the minimal body.

## Description

Replace the minimal formatter and repeat the body tests with the common envelope. The behaviour itself is proven in US-008 and US-011.

## Acceptance Criteria

1. **Given** any refusal, **when** its body is checked against the Common SRS schema, **then** it is valid.
2. **Given** an expired token and a forged token, **when** both are sent, **then** the bodies are still equal except for the correlation ID.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-118](Tasks/TASK-118.md) | Implement the error envelope | Implementation |
| [TASK-119](Tasks/TASK-119.md) | Test that bodies reveal nothing | Security |
