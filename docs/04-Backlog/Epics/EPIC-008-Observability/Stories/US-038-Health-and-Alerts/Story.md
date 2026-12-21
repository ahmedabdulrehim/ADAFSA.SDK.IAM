# US-038 Report health and define alerts

| Field | Value |
|---|---|
| ID | US-038 |
| Parent Epic | [EPIC-008](../../Epic.md) Observability |
| Phase | P7 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-014 |
| Related SRS requirements | SDK-AUTH-FR-062, SDK-AUTH-OBS-003 |
| SDK share of Part A | - |
| Depends on | US-011, US-029, US-036 |
| Blocking questions | None |
| Questions with an interim rule | OQ-23, OQ-34 |

## User Story

As an operations engineer, I want health states and alert rules for identity problems, so that I learn about them before users do.

## Business Context

FR-062 and OBS-003 are Should, but Must requirements rely on them (CF-27). Thresholds come from the OMH process.

## Description

Combine key state, event lag and cache state. Describe three alert rules.

## Acceptance Criteria

1. **Given** blocked metadata for all issuers, **when** time passes, **then** health is degraded, and unhealthy after `MaxCacheHours`.
2. **Given** blocked metadata for one of two issuers, **when** `MaxCacheHours` passes, **then** health stays degraded.
3. **Given** the alert documentation, **when** an operator reads it, **then** three rules exist with queries and thresholds to fill in.

### Specification criteria to prove

- AC-014-04: Blocking the metadata address turns health to degraded, then unhealthy after `Auth.Keys.MaxCacheHours`.
- AC-014-08: Rule definitions exist for authentication failures, metadata refresh failures and resolver failures, with thresholds as settings.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-098](Tasks/TASK-098.md) | Implement the health check | Implementation |
| [TASK-099](Tasks/TASK-099.md) | Define the alert rules | Documentation |
