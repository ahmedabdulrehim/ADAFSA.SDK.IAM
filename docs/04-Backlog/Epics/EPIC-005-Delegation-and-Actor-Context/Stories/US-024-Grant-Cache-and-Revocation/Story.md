# US-024 Cache grants and drop revoked ones

| Field | Value |
|---|---|
| ID | US-024 |
| Parent Epic | [EPIC-005](../../Epic.md) Delegation and actor context |
| Phase | P5 |
| Priority | Should |
| Story points | Not estimated: blocked by OQ-02, OQ-11 |
| Related specifications | SPEC-AUTH-008 |
| Related SRS requirements | SDK-AUTH-FR-041 |
| SDK share of Part A | - |
| Depends on | US-023 |
| Blocking questions | OQ-02, OQ-11 |
| Questions with an interim rule | None |

## User Story

As a company owner, I want a withdrawn empowerment to stop working at once, so that a former employee cannot act for my company.

## Business Context

Grants are cached for up to 60 seconds. The event format and the Caching SDK contract are open.

## Description

Cache positive grants and mark revoked grants after the event.

## Acceptance Criteria

1. **Given** a cached grant, **when** a DelegationRevoked event is processed, **then** the next request asks the resolver.
2. **Given** a refused check, **when** the same request is sent again, **then** the resolver is asked again.
3. **Given** a grant that ends in 10 seconds, **when** 11 seconds pass, **then** it is no longer used.

### Specification criteria to prove

- AC-008-03: After a DelegationRevoked event, the next request is checked against the resolver.
- AC-008-04: A refused check is asked again on the next request.
- AC-008-05: No grant is used after its ValidUntil.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-062](Tasks/TASK-062.md) | Implement the grant cache | Implementation |
| [TASK-063](Tasks/TASK-063.md) | Handle DelegationRevoked | Implementation |
| [TASK-064](Tasks/TASK-064.md) | Test revocation end to end | Testing |
