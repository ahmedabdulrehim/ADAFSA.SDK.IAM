# US-008 Validate tokens of one issuer

| Field | Value |
|---|---|
| ID | US-008 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Related SRS requirements | SDK-AUTH-FR-001, SDK-AUTH-FR-050 |
| SDK share of Part A | SS-IAM-FR-012, SS-IAM-FR-013, SS-IAM-FR-051, SS-IAM-FR-082 |
| Depends on | US-007, US-016, US-039 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03 |

## User Story

As a service team, I want invalid tokens rejected before my code runs, so that I do not write security checks.

## Business Context

Microsoft libraries do the validation. The SDK sets them up strictly.

## Description

Configure JwtBearer for one issuer with all checks, and classify failures.

## Acceptance Criteria

1. **Given** a token with changed payload, wrong issuer, wrong audience or expired beyond the skew, **when** it is sent, **then** the caller gets 401.
2. **Given** an unsigned token or one with an algorithm outside the allow-list, **when** it is sent, **then** the caller gets 401.
3. **Given** a valid token, **when** it is sent, **then** the request reaches the endpoint.
4. **Given** an expired token, a forged token and no token, **when** they are sent, **then** the three bodies are equal except for the correlation ID.

### Specification criteria to prove

- AC-003-01: A token with changed payload, wrong issuer, wrong audience or expiry beyond the skew is rejected with 401.
- AC-003-02: An unsigned token and a token signed with an algorithm outside the allow-list are rejected with 401.
- AC-005-01: Expired and forged tokens return identical 401 bodies apart from the correlation ID, with a WWW-Authenticate Bearer header.
- AC-005-02: A request without a token returns the same body as an invalid token.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-021](Tasks/TASK-021.md) | Configure the bearer scheme | Implementation |
| [TASK-022](Tasks/TASK-022.md) | Classify validation failures | Implementation |
| [TASK-023](Tasks/TASK-023.md) | Test token attacks | Security |
