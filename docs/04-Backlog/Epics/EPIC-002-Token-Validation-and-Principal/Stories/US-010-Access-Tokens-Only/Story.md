# US-010 Accept only access tokens

| Field | Value |
|---|---|
| ID | US-010 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-003 |
| Related SRS requirements | SDK-AUTH-FR-004 |
| SDK share of Part A | - |
| Depends on | US-009 |
| Blocking questions | None |
| Questions with an interim rule | OQ-05 |

## User Story

As a security officer, I want ID tokens and other token types refused, so that a sign-in proof cannot be used as API access.

## Business Context

An ID token can have a valid signature and even the right audience.

## Description

Check that the token has the marks of an access token, as the mapping profile defines them.

## Acceptance Criteria

1. **Given** an ID token with the API audience, **when** it is sent, **then** the caller gets 401.
2. **Given** an ID token with a `roles` claim and the API audience, **when** it is sent, **then** the caller gets 401.
3. **Given** an application token without roles but with the application marker, **when** it is sent, **then** this check accepts it.

### Specification criteria to prove

- AC-003-07: An ID token with the API audience is rejected with 401.
- AC-003-08: An ID token that carries a `roles` claim and the API audience is rejected with 401.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-026](Tasks/TASK-026.md) | Implement the token type check | Implementation |
| [TASK-027](Tasks/TASK-027.md) | Test other token types | Testing |
