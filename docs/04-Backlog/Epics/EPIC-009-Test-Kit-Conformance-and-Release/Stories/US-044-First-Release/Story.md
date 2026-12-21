# US-044 Release the first complete version

| Field | Value |
|---|---|
| ID | US-044 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Must |
| Story points | Not estimated: blocked by OQ-22 |
| Related specifications | SPEC-AUTH-001 |
| Related SRS requirements | SDK-AUTH-NFR-006, SDK-AUTH-SEC-005 |
| SDK share of Part A | - |
| Depends on | US-018, US-034, US-037, US-038, US-041, US-042, US-043, US-045, US-047 |
| Blocking questions | OQ-22 |
| Questions with an interim rule | OQ-03 |

## User Story

As a release manager, I want a published version with complete evidence, so that service teams can start to use it.

## Business Context

The template publishes unsigned packages, while the SRS requires signing. Use in production waits for OQ-22.

## Description

Review security and compliance, publish the first version with all features and install it in a test service. US-027 and US-046 are not needed for this version, but production use needs them.

## Acceptance Criteria

1. **Given** a release run on `main`, **when** the approver accepts it, **then** three packages with the same version are in `adafsa-sdk`.
2. **Given** the published packages, **when** a new service installs them, **then** it builds and refuses a call without a token.
3. **Given** the decision on OQ-22, **when** the release notes are written, **then** they state the signing status, and unsigned packages are marked as not for production.

### Specification criteria to prove

- None directly. This story enables later ones.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- The blocking questions are answered, and the specification is updated with the answer.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-110](Tasks/TASK-110.md) | Complete the security review | Security |
| [TASK-111](Tasks/TASK-111.md) | Complete the compliance checklist | CI/CD |
| [TASK-112](Tasks/TASK-112.md) | Publish and install the complete version | CI/CD |
| [TASK-113](Tasks/TASK-113.md) | Decide and add package signing | Security |
