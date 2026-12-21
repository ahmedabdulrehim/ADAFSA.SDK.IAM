# US-018 Allow controlled public reading

| Field | Value |
|---|---|
| ID | US-018 |
| Parent Epic | [EPIC-003](../../Epic.md) Endpoint protection and error responses |
| Phase | P3 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-05, OQ-06 |
| Related specifications | SPEC-AUTH-006 |
| Related SRS requirements | SDK-AUTH-FR-005 |
| SDK share of Part A | SS-IAM-FR-053 |
| Depends on | US-014, US-017 |
| Blocking questions | OQ-05, OQ-06 |
| Questions with an interim rule | OQ-07, OQ-08, OQ-39 |

## User Story

As a portal team, I want read-only endpoints that work without a signed-in user, so that visitors can see public data.

## Business Context

A registered channel must still identify itself. The declaration form and the channel client rule are open.

## Description

Add the PublicRead marker, its checks and its start-up list.

## Acceptance Criteria

1. **Given** a PublicRead endpoint, **when** it is called without a channel client token, **then** the caller gets 401.
2. **Given** a PublicRead marker on POST, **when** the service starts, **then** it stops and names the endpoint.
3. **Given** two PublicRead endpoints, **when** the service starts, **then** the log lists both with method, route and response type.

### Specification criteria to prove

- AC-006-02: A PublicRead endpoint rejects a call without a channel client token with 401.
- AC-006-03: The start-up log lists every PublicRead endpoint.
- AC-006-04: PublicRead on a write operation makes start-up fail.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-047](Tasks/TASK-047.md) | Implement marker and policy | Implementation |
| [TASK-048](Tasks/TASK-048.md) | Add start-up checks and list | Security |
