# US-039 Create test tokens without a real tenant

| Field | Value |
|---|---|
| ID | US-039 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P2 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-FR-070 |
| SDK share of Part A | - |
| Depends on | US-002 |
| Blocking questions | None |
| Questions with an interim rule | OQ-36 |

## User Story

As a service developer, I want to create any test token in my unit tests, so that I do not wait for test accounts.

## Business Context

This comes first in the authentication phase, because all later tests use it. The SRS rules on issuers conflict here (OQ-36).

## Description

Build an in-process issuer with metadata, keys and tokens, and builders for tokens and principals.

## Acceptance Criteria

1. **Given** a unit test, **when** it asks for a token with a type, roles and level, **then** it gets a signed token that the SDK accepts.
2. **Given** a test of a refusal, **when** it asks for a broken token, **then** it gets an expired, wrong-audience, wrong-key or ID token.

### Specification criteria to prove

- AC-015-01: A unit test issues a token for any principal type and permission set.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-100](Tasks/TASK-100.md) | Implement the test issuer | Implementation |
| [TASK-101](Tasks/TASK-101.md) | Implement token and principal builders | Implementation |
