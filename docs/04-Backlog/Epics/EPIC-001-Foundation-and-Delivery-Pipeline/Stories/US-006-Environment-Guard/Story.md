# US-006 Refuse test issuers in protected environments

| Field | Value |
|---|---|
| ID | US-006 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-002 |
| Related SRS requirements | SDK-AUTH-FR-007, SDK-AUTH-SEC-003, SDK-AUTH-NFR-009 |
| SDK share of Part A | SS-IAM-FR-008 |
| Depends on | US-005 |
| Blocking questions | None |
| Questions with an interim rule | OQ-19 |

## User Story

As a security officer, I want services that refuse test issuers outside DEV and TEST, so that test accounts never open production.

## Business Context

A wrong setting copied from TEST must not reach production.

## Description

Compare issuer class and test issuer with the current environment at start-up.

## Acceptance Criteria

1. **Given** environment PROD, UAT or DR and an issuer marked TEST, **when** the service starts, **then** it stops and names the issuer.
2. **Given** environment DEV and the same issuer, **when** the service starts, **then** it runs.
3. **Given** the test kit's issuer in `Auth.Issuers[]`, marked as production, **when** the service starts, **then** it stops.
4. **Given** environment name "PRDO" and a test issuer, **when** the service starts, **then** it stops.
5. **Given** DR settings with production issuers, **when** the service starts, **then** it runs and no setting names a region.

### Specification criteria to prove

- AC-002-02: A service in PROD, UAT or DR with an issuer marked DEV or TEST fails at start-up and names the issuer.
- AC-002-03: The same issuer is accepted in DEV and TEST.
- AC-002-04: A service in UAT, PROD or DR with any `Auth.TestIssuer` content fails at start-up.
- AC-002-05: A service with an unknown environment name applies the protected rules.
- AC-002-06: With DR configuration from the replica, the service starts with production issuers and no setting names a region.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-017](Tasks/TASK-017.md) | Implement the environment guard | Security |
| [TASK-018](Tasks/TASK-018.md) | Test the guard with a running host | Testing |
