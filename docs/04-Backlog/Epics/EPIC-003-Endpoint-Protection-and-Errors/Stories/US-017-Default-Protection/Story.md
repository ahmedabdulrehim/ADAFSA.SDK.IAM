# US-017 Protect every endpoint by default

| Field | Value |
|---|---|
| ID | US-017 |
| Parent Epic | [EPIC-003](../../Epic.md) Endpoint protection and error responses |
| Phase | P3 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-002, SPEC-AUTH-006, SPEC-AUTH-008 |
| Related SRS requirements | SDK-AUTH-FR-006, SDK-AUTH-FR-005, SDK-AUTH-FR-023, SDK-AUTH-FR-024 |
| SDK share of Part A | SS-IAM-FR-053, SS-IAM-FR-082 |
| Depends on | US-015, US-016 |
| Blocking questions | None |
| Questions with an interim rule | OQ-01, OQ-02, OQ-05, OQ-06, OQ-07, OQ-08, OQ-39 |

## User Story

As a security officer, I want endpoints protected even if a developer forgets the marker, so that no data is exposed by mistake.

## Business Context

API Management and the service mesh are not enough. Each service must check by itself.

## Description

Add a fallback policy that needs a User principal, and refuse the framework's anonymous marker.

## Acceptance Criteria

1. **Given** a new service with only `AddUdpAuth` and `UseUdpAuth`, **when** an unmarked endpoint is called without a token, **then** the caller gets 401.
2. **Given** a direct call inside the cluster, **when** it has no token, **then** it gets the same 401 as through the gateway.
3. **Given** a request with an acting-for header that the SDK cannot check yet, **when** it reaches any endpoint, **then** the caller gets 403 `AUTH_DELEGATION_DENIED`.
4. **Given** an endpoint with the framework's anonymous marker, **when** the service starts, **then** it stops and names the endpoint.

### Specification criteria to prove

- AC-002-01: A new service is protected with `AddUdpAuth` and `UseUdpAuth` only.
- AC-006-01: An endpoint without any marker rejects a call without a user token with 401.
- AC-006-05: A direct call inside the cluster gives the same 401 or 403 as a call through API Management.
- AC-006-06: An internal call without a token is rejected with 401.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-043](Tasks/TASK-043.md) | Implement the fallback policy | Implementation |
| [TASK-044](Tasks/TASK-044.md) | Implement the endpoint inspector | Implementation |
| [TASK-045](Tasks/TASK-045.md) | Refuse unchecked acting-for headers | Security |
| [TASK-046](Tasks/TASK-046.md) | Test that network position grants nothing | Security |
