# US-045 Publish a preview for pilot teams

| Field | Value |
|---|---|
| ID | US-045 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P5 |
| Priority | Must |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-001 |
| Related SRS requirements | SDK-AUTH-NFR-006 |
| SDK share of Part A | - |
| Depends on | US-003, US-004, US-006, US-013, US-017, US-020, US-022, US-032 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03, OQ-22 |

## User Story

As a pilot team, I want an early version from the official feed, so that I can give feedback before all external contracts are known.

## Business Context

Delegation, revocation, on-behalf-of and the TAMM feature wait for other teams. User token validation and permissions do not. Workload calls work only toward services without the SDK, because DP-21 refuses application tokens until OQ-05 is answered. The resilience values (OQ-25) are not known yet. The SDK ships no invented defaults, so each pilot service sets them itself, and the release notes say so.

## Description

Publish the finished part through the normal pipeline, marked as preview and not for production.

## Acceptance Criteria

1. **Given** a release run on `main`, **when** the approver accepts it, **then** three packages with the same version are in `adafsa-sdk`.
2. **Given** the published packages, **when** a pilot service installs them, **then** it builds and refuses a call without a token.
3. **Given** the release notes, **when** they are read, **then** they list the missing features and say that the packages are unsigned and not for production.

### Specification criteria to prove

- AC-001-02: A run on `main` produces three packages with the same version and publishes them to `adafsa-sdk` after approval.
- AC-001-07: A preview package says "preview, not for production" in its description and release notes, and the release notes list the missing features, the interim rules and the unsigned status.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-114](Tasks/TASK-114.md) | Publish the preview packages | CI/CD |
| [TASK-115](Tasks/TASK-115.md) | Support one pilot service | Testing |
