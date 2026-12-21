# US-043 Explain the SDK to service teams

| Field | Value |
|---|---|
| ID | US-043 |
| Parent Epic | [EPIC-009](../../Epic.md) Test kit, conformance and release |
| Phase | P8 |
| Priority | Should |
| Story points | 3 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-015 |
| Related SRS requirements | SDK-AUTH-NFR-008 |
| SDK share of Part A | - |
| Depends on | US-026, US-036, US-040 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a developer without IAM knowledge, I want a guide that leads me to a protected service, so that I do not need an IAM expert.

## Business Context

Other stories write single pages. This story joins them and tests them with a real reader.

## Description

Write the quick start and check the whole guide.

## Acceptance Criteria

1. **Given** a developer without IAM knowledge, **when** they follow the guide alone, **then** their new service is protected and its tests pass.
2. **Given** a code sample in the guide, **when** the pipeline runs, **then** the sample is compiled.

### Specification criteria to prove

- AC-015-03: A developer without IAM knowledge protects a new service by following the guide alone.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-108](Tasks/TASK-108.md) | Write quick start and overview | Documentation |
| [TASK-109](Tasks/TASK-109.md) | Try the guide with a new user | Testing |
