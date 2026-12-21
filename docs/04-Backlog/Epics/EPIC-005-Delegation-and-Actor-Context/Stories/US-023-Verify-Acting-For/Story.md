# US-023 Verify who the user acts for

| Field | Value |
|---|---|
| ID | US-023 |
| Parent Epic | [EPIC-005](../../Epic.md) Delegation and actor context |
| Phase | P5 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-10, OQ-11 |
| Related specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-013 |
| Related SRS requirements | SDK-AUTH-FR-040, SDK-AUTH-FR-044, SDK-AUTH-FR-021, SDK-AUTH-FR-035 |
| SDK share of Part A | SS-IAM-FR-016, SS-IAM-FR-040 |
| Depends on | US-020, US-030, US-032 |
| Blocking questions | OQ-10, OQ-11 |
| Questions with an interim rule | OQ-05, OQ-12, OQ-17, OQ-25, OQ-26, OQ-27 |

## User Story

As a company representative, I want to act for my company only where I am empowered, so that nobody else can act for it.

## Business Context

The Delegation Service has no SRS yet. Header and resolver formats are open.

## Description

Read the header, ask the resolver and refuse if there is no grant for this permission.

## Acceptance Criteria

1. **Given** a user who is not empowered for an establishment, **when** they send it in the header, **then** the caller gets 403 `AUTH_DELEGATION_DENIED`.
2. **Given** the resolver is not available, **when** a delegated request arrives, **then** it gets 503 and the endpoint is not called.
3. **Given** a delegate who may view but not submit, **when** they submit, **then** the caller gets 403.

### Specification criteria to prove

- AC-008-01: A request acting for an establishment the user is not empowered for is rejected with 403 `AUTH_DELEGATION_DENIED`.
- AC-008-02: With the resolver unavailable, the request gets 503 and never continues without delegation.
- AC-008-06: A delegate allowed to view but not to submit is rejected with 403 on submit.
- AC-007-02: Each of the seven requirement types can be declared and is enforced.
- AC-013-01: With the resolver timing out, the circuit opens, and requests get 503 without a resolver call while it is open.
- AC-013-02: When the resolver recovers, the circuit closes and requests succeed without restart.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-058](Tasks/TASK-058.md) | Implement header parser and resolver interface | Implementation |
| [TASK-059](Tasks/TASK-059.md) | Implement the default resolver | Implementation |
| [TASK-060](Tasks/TASK-060.md) | Connect delegation to authorization | Implementation |
| [TASK-061](Tasks/TASK-061.md) | Add a fake resolver to the test kit | Testing |
