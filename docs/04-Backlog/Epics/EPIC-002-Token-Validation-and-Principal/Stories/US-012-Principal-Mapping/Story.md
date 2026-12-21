# US-012 Map claims to one principal

| Field | Value |
|---|---|
| ID | US-012 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-004 |
| Related SRS requirements | SDK-AUTH-FR-010, SDK-AUTH-FR-013, SDK-AUTH-FR-014, SDK-AUTH-FR-016, SDK-AUTH-FR-026 |
| SDK share of Part A | SS-IAM-FR-016, SS-IAM-NFR-005 |
| Depends on | US-010 |
| Blocking questions | None |
| Questions with an interim rule | OQ-09, OQ-14, OQ-17, OQ-18 |

## User Story

As a service developer, I want one principal with clear fields, so that I never read provider claims.

## Business Context

The identity product may change. Services must not notice.

## Description

Create the principal model, mapping profiles and the mapper for the required fields.

## Acceptance Criteria

1. **Given** a staff token and a customer token, **when** they are mapped, **then** both give the same type with different identity tenants.
2. **Given** a user whose e-mail address changed, **when** a new token is mapped, **then** SubjectId is the same.
3. **Given** a valid token and an `X-User-Id` header of another person, **when** the request is processed, **then** the principal is the token's subject.
4. **Given** the source of the reference service, **when** it is scanned, **then** no provider claim name is found.

### Specification criteria to prove

- AC-004-01: A code scan of the reference service finds no reads of `oid`, `tid`, `scp` or `roles` outside the SDK.
- AC-004-04: Changing a user's e-mail address does not change SubjectId.
- AC-004-05: Workforce and customer principals carry different IdentityTenantId values.
- AC-004-06: The principal has no business-tenant field.
- AC-004-08: A request with an `X-User-Id` header of another user is processed as the token's subject.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-031](Tasks/TASK-031.md) | Create the principal model | Implementation |
| [TASK-032](Tasks/TASK-032.md) | Create mapping profiles and mapper | Implementation |
| [TASK-033](Tasks/TASK-033.md) | Scan for provider claims and test headers | Security |
