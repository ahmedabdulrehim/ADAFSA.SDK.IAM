# US-013 Map assurance level, unit and provider

| Field | Value |
|---|---|
| ID | US-013 |
| Parent Epic | [EPIC-002](../../Epic.md) Token validation and principal |
| Phase | P2 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-004 |
| Related SRS requirements | SDK-AUTH-FR-017, SDK-AUTH-FR-010 |
| SDK share of Part A | SS-IAM-FR-016, SS-IAM-NFR-005 |
| Depends on | US-012 |
| Blocking questions | None |
| Questions with an interim rule | OQ-17, OQ-18 |

## User Story

As a service developer, I want the user's assurance level and unit on the principal, so that I can write rules with them.

## Business Context

Level sources differ for staff and customers. The staff source is not fully defined (OQ-17).

## Description

Add value rules for assurance, organizational unit and identity provider.

## Acceptance Criteria

1. **Given** a token without a known level, **when** it is mapped, **then** the level is Basic.
2. **Given** a staff token with a unit, **when** it is mapped, **then** OrgUnitId is set.
3. **Given** a customer token, **when** it is mapped, **then** OrgUnitId is empty, even if the claim is present.

### Specification criteria to prove

- AC-004-07: A staff principal exposes OrgUnitId; a customer principal has none.
- AC-004-10: A token without a recognised assurance value is mapped to Basic (SS-IAM-FR-016).

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-034](Tasks/TASK-034.md) | Implement the value rules | Implementation |
| [TASK-035](Tasks/TASK-035.md) | Document the profiles | Documentation |
