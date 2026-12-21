# Implementation Progress

Baseline: `docs/` (plan, backlog, specifications), `UDP Engineering Workflow Standard.pdf`,
template `ADAFSA.Sdk.Templates`. Statuses: Not Started, In Progress, Implemented, Tested,
Completed, Blocked. "Completed" here means built and tested locally; the Definition of Done
also needs two reviewers and a green pipeline run, which happen outside this workspace.

## Pull requests

Each PR is a local branch stacked on the previous one, measured against its parent
(added + deleted lines, Workflow Standard limit 400). Nothing is pushed.

| # | Branch | Title | Tasks | Lines | Build | Tests |
|---|---|---|---|---|---|---|
| 1 | `build/TASK-005-solution-layout` | build: add solution, package projects and shared build files | TASK-005, TASK-006 | 247 | Pass, 0 warnings | Locked restore pass; pack shows `[x.y.z]` |

## Tasks

| Task | Description | Docs | Status | Files | Tests | Blockers |
|---|---|---|---|---|---|---|
| TASK-001..004 | Decisions, access, token measurement (US-001) | SPEC-AUTH-001/002 | Blocked | - | - | External owners, tenants and Azure DevOps access |
| TASK-005 | Solution, projects and folders | SPEC-AUTH-001 §8 | In Progress | `ADAFSA.Sdk.Auth.slnx`, `global.json`, `nuget.config`, `src/*` | Locked restore, build | Test and sample projects follow in PR 2 |
| TASK-006 | Shared build files | SPEC-AUTH-001, DP-26 | Completed | `Directory.Build.props/.targets`, `Directory.Packages.props`, `BannedSymbols.txt` | Pack TestKit: dependencies `[0.1.7]`, commit from env | - |

## Rulings and open points

- No Jira keys exist for these tasks. Branch names and commit footers use the backlog task ID
  (`Refs: TASK-005`). Replace with `UDP-<number>` before opening the PRs.
- US-001 (decisions, access) is external. Work proceeds on the interim rules DP-01 to DP-31
  as the plan allows ("can merge, cannot be accepted").
- `docs/00-Template-Analysis/` (TPL/TCN rules, compliance checklist) is referenced but not
  in the baseline. The template's `sdk-package.yml` and `Validate-Pipelines.ps1` are used instead.
- DP-26 "newest .NET 10 SDK patch": `global.json` pins 10.0.405 (installed locally) with
  `rollForward: latestPatch`. Confirm the build agents have it.
- Central package management (`Directory.Packages.props`) keeps versions in one file; the
  template validator's wording ("reference ... not just define its version") matches it.
- xUnit v3 (`xunit.v3`) with the VSTest adapter, because the template runs
  `dotnet test --logger trx --collect:"XPlat Code Coverage"`.
