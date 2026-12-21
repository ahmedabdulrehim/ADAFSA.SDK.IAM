# US-004 Stop unwanted dependencies and API breaks

| Field | Value |
|---|---|
| ID | US-004 |
| Parent Epic | [EPIC-001](../../Epic.md) Foundation and delivery pipeline |
| Phase | P1 |
| Priority | Must |
| Story points | 5 (initial proposal; the team confirms it) |
| Related specifications | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-013 |
| Related SRS requirements | SDK-AUTH-NFR-006, SDK-AUTH-SEC-005, SDK-AUTH-FR-036, SDK-AUTH-SEC-001, SDK-AUTH-NFR-004 |
| SDK share of Part A | - |
| Depends on | US-002 |
| Blocking questions | None |
| Questions with an interim rule | OQ-03, OQ-22 |

## User Story

As a security reviewer, I want automatic checks for dependencies, blocking calls and public API changes, so that problems are found in the pull request.

## Business Context

The SRS forbids Microsoft Graph, own cryptography and own token parsing. The template compares API snapshots.

## Description

Add snapshots, lock file checks, banned symbols and a source scan.

## Acceptance Criteria

1. **Given** a pull request that adds a Microsoft Graph package, **when** the tests run, **then** the dependency test fails and names the package.
2. **Given** a pull request that removes a public member without a higher major version, **when** the pipeline runs, **then** the API gate fails.
3. **Given** a dependency with a known critical vulnerability, **when** restore runs, **then** the build stops.
4. **Given** SDK code that waits on a task with `.Result` or parses a token itself, **when** the build or scan runs, **then** it fails.

### Specification criteria to prove

- AC-001-03: A pull request that removes a public member without a higher major version fails.
- AC-001-04: A dependency with a known critical vulnerability stops the pipeline before Publish.
- AC-001-05: No lock file of a packable project contains a `Microsoft.Graph` package.
- AC-003-11: The SDK source contains no own token parsing or cryptography, and token work uses only the libraries named in SEC-001. Azure Identity is used only for the shared credential type.
- AC-013-05: The build fails when SDK code uses a blocking wait on a task.

## Definition of Done

- All acceptance criteria and specification criteria above are proven by an automated test or a named evidence record.
- Code review is complete, and the public API snapshot is updated if the API changed.
- Pages in `docs/` describe the implemented behaviour and settings.
- The pipeline run is green, with no new skipped test.
- Open interim rules are named in the pull request.

## Child Tasks

| Task | Title | Type |
|---|---|---|
| [TASK-011](Tasks/TASK-011.md) | Add public API snapshots | Testing |
| [TASK-012](Tasks/TASK-012.md) | Check forbidden dependencies | Security |
| [TASK-013](Tasks/TASK-013.md) | Ban blocking calls and scan for own token code | Security |
