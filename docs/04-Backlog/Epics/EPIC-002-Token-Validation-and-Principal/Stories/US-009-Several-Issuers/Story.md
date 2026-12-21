# US-009 Trust several issuers at once

| Field | Value |
|---|---|
| ID | US-009 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-003 |
| Related SRS requirements | SDK-AUTH-FR-003 |
| SDK share of Part A | SS-IAM-FR-010, SS-IAM-FR-041 |
| Depends on | US-008 |
| Blocking questions | None |
| Questions with an interim rule | OQ-19 |

## User Story

As a service team, I want staff and customer tokens accepted in one service, so that one service can serve both groups.

## Business Context

Staff and customers use separate tenants. Keys of one tenant must never be valid for the other.

## Description

Create one scheme per issuer and choose by the issuer value in the token.

## Acceptance Criteria

1. **Given** two configured issuers, **when** each sends a token, **then** both are accepted.
2. **Given** a token that names issuer A but is signed with a key of issuer B, **when** it is sent, **then** the caller gets 401.
3. **Given** a token of an issuer that is not configured, **when** it is sent, **then** the caller gets 401 without a metadata call.

### Specification criteria to prove

- AC-003-05: Tokens of two configured issuers are accepted in the same service; a token of an unlisted issuer is rejected with 401.
- AC-003-06: A token that names issuer A but is signed with a key of issuer B is rejected.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-024](Tasks/TASK-024.md) | Implement the scheme selector | Implementation |
| [TASK-025](Tasks/TASK-025.md) | Test issuer separation | Security |
