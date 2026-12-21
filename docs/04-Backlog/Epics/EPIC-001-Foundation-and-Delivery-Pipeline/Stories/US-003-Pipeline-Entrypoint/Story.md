# US-003 Connect the shared pipeline template

| Field | Value |
|---|---|
| ID | US-003 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-001 |
| Related SRS requirements | SDK-AUTH-NFR-006 |
| SDK share of Part A | - |
| Depends on | US-002 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03, OQ-22 |

## User Story

As a release manager, I want the Auth SDK built by the shared template, so that it has the same checks and evidence as other SDKs.

## Business Context

The template contract is fixed. Its validator does not know this SDK yet.

## Description

Add the entrypoint and variables, propose the validator change and complete a validation-only run.

## Acceptance Criteria

1. **Given** the pipeline entrypoint, **when** a validation-only run on `main` finishes, **then** Build and Scan pass and nothing is published.
2. **Given** three packed packages, **when** the template verifies them, **then** the dependencies between them are `[x.y.z]` and the step passes.

### Specification criteria to prove

- AC-001-06: Dependencies between the three packages are written as `[x.y.z]`, and the template's verification step passes.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-008](Tasks/TASK-008.md) | Add pipeline entrypoint and variables | CI/CD |
| [TASK-009](Tasks/TASK-009.md) | Propose the validator change to the template owners | CI/CD |
| [TASK-010](Tasks/TASK-010.md) | Complete a validation-only run | CI/CD |
