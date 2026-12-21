# US-011 Survive key changes and issuer outages

| Field | Value |
|---|---|
| ID | US-011 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Related SRS requirements | SDK-AUTH-FR-002, SDK-AUTH-NFR-003, SDK-AUTH-FR-052 |
| SDK share of Part A | SS-IAM-FR-014 |
| Depends on | US-009, US-030 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03, OQ-30 |

## User Story

As an operations engineer, I want services that keep working when an issuer is slow or changes keys, so that an identity incident does not stop the platform.

## Business Context

The limit is 24 hours with cached keys. After that, requests must be refused.

## Description

Control refresh, rate limit and maximum age, and expose the key state.

## Acceptance Criteria

1. **Given** a key rollover at the issuer, **when** a token with the new key arrives, **then** it is accepted without restart.
2. **Given** 100 tokens with unknown keys within the refresh interval, **when** they are sent, **then** at most one metadata refresh happens.
3. **Given** the metadata address is blocked, **when** less than `MaxCacheHours` has passed, **then** tokens are accepted.
4. **Given** the metadata address is blocked, **when** more than `MaxCacheHours` has passed, **then** requests get 503.

### Specification criteria to prove

- AC-003-03: After the issuer rolls its key, a token signed with the new key is accepted without restart.
- AC-003-04: One hundred tokens with unknown key identifiers inside the refresh interval cause at most one metadata refresh.
- AC-003-10: With metadata blocked, tokens are accepted until `Auth.Keys.MaxCacheHours`, then requests get 503.
- AC-005-05: With no valid cached keys and the issuer unreachable, requests receive 503 with `AUTH_DEPENDENCY_UNAVAILABLE`, never 200.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-028](Tasks/TASK-028.md) | Configure metadata refresh | Implementation |
| [TASK-029](Tasks/TASK-029.md) | Track the key state | Implementation |
| [TASK-030](Tasks/TASK-030.md) | Test outage and recovery | Testing |
