# US-034 Prove safe caching and concurrency

| Field | Value |
|---|---|
| ID | US-034 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-013 |
| Related SRS requirements | SDK-AUTH-FR-046, SDK-AUTH-NFR-004 |
| SDK share of Part A | - |
| Depends on | US-024, US-028, US-033 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a security officer, I want proof that tokens are not shared or mixed, so that one user never gets the identity of another.

## Business Context

These properties cross several features, so they are proven after all are complete.

## Description

Run a mixed load and inspect the shared cache.

## Acceptance Criteria

1. **Given** the complete test run, **when** the shared cache is read, **then** it holds no token and no key.
2. **Given** many parallel requests of different users, **when** they use all features, **then** no result belongs to another user.

### Specification criteria to prove

- AC-013-03: After a full test run, the shared cache contains no token and no key.
- AC-013-04: A concurrency test with 1,000 parallel requests of 50 users shows no mixed principals and no thread-pool starvation.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-089](Tasks/TASK-089.md) | Inspect the shared cache | Security |
| [TASK-090](Tasks/TASK-090.md) | Run the mixed load test | Testing |
