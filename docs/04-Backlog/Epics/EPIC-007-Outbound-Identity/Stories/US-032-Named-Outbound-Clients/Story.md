# US-032 Call other services through named clients

| Field | Value |
|---|---|
| ID | US-032 |
| Parent Epic | [EPIC-007](../../Epic.md) Outbound identity |
| Phase | P4 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-012 |
| Related SRS requirements | SDK-AUTH-FR-033, SDK-AUTH-FR-034, SDK-AUTH-NFR-002 |
| SDK share of Part A | - |
| Depends on | US-015, US-030, US-031 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03, OQ-20 |

## User Story

As a service developer, I want an HTTP client that adds the right token, so that I never handle tokens myself.

## Business Context

A user token must never reach an external system.

## Description

Create the named client with workload mode, checks for external clients, token cache and trace context.

## Acceptance Criteria

1. **Given** an external client with mode Forward or OnBehalfOf, **when** the service starts, **then** it stops and names the client.
2. **Given** 1,000 calls with a valid cached token, **when** they are sent, **then** no token request is made.
3. **Given** a call to a second service, **when** the trace is read, **then** both spans share the trace ID and the correlation identifier was sent.

### Specification criteria to prove

- AC-012-05: The downstream span shares the trace ID of the caller, and the correlation ID is sent.
- AC-012-06: Configuring Forward for a client marked External fails at start-up.
- AC-012-07: One thousand calls with a valid cached token cause no token request.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-083](Tasks/TASK-083.md) | Implement the named client | Implementation |
| [TASK-084](Tasks/TASK-084.md) | Implement token acquisition and cache | Implementation |
| [TASK-085](Tasks/TASK-085.md) | Check external clients at start-up | Security |
