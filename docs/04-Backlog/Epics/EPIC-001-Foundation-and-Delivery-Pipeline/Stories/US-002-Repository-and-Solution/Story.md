# US-002 Create the repository and solution

| Field | Value |
|---|---|
| ID | US-002 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-001 |
| Related SRS requirements | SDK-AUTH-NFR-005 |
| SDK share of Part A | - |
| Depends on | US-001 |
| Blocking questions | None |
| Questions with an interim rule | None |

## User Story

As a SDK developer, I want a solution that builds with the template's rules, so that I can add features without changing the build.

## Business Context

The template defines packaging rules but supplies no source skeleton.

## Description

Create the layout of SPEC-AUTH-001, shared build files and an empty reference service.

## Acceptance Criteria

1. **Given** a clean clone, **when** `dotnet build ADAFSA.Sdk.Auth.slnx -c Release` runs, **then** all projects build for `net10.0` without warnings.
2. **Given** the reference service, **when** it starts, **then** a minimal API endpoint and a controller action answer.

### Specification criteria to prove

- AC-001-01: All packages target `net10.0`, and the reference service runs a minimal API endpoint and a controller action.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-005](Tasks/TASK-005.md) | Create solution, projects and folders | Implementation |
| [TASK-006](Tasks/TASK-006.md) | Add shared build files | CI/CD |
| [TASK-007](Tasks/TASK-007.md) | Add the reference service | Implementation |
