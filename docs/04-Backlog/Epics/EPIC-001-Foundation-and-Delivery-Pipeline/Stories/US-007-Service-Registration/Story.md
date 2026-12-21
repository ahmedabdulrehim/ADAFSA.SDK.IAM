# US-007 Register the SDK with two calls

| Field | Value |
|---|---|
| ID | US-007 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-002 |
| Related SRS requirements | SDK-AUTH-FR-006 |
| SDK share of Part A | SS-IAM-FR-053 |
| Depends on | US-005 |
| Blocking questions | None |
| Questions with an interim rule | OQ-01, OQ-02 |

## User Story

As a service developer, I want one call to register and one to enable the SDK, so that I cannot get the order wrong.

## Business Context

The order of authentication and authorization middleware is a common source of mistakes.

## Description

Provide the registration methods for web services and for workers. Security behaviour follows in later stories.

## Acceptance Criteria

1. **Given** a service with `AddUdpAuth` and `UseUdpAuth`, **when** it starts, **then** all SDK services resolve and the middleware order is correct.
2. **Given** a service that calls only `UseUdpAuth`, **when** it starts, **then** it stops with a message that names the missing call.
3. **Given** a worker host with `AddUdpAuthCore`, **when** it starts, **then** it runs without ASP.NET Core.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-019](Tasks/TASK-019.md) | Create the registration methods | Implementation |
| [TASK-020](Tasks/TASK-020.md) | Connect the reference service and a worker test | Testing |
