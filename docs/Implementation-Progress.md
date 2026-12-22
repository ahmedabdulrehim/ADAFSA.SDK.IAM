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
| 1 | `build/TASK-005-solution-layout` | build: add solution, package projects and shared build files | TASK-005, TASK-006 | 273 | Pass, 0 warnings | Locked restore pass; pack shows `[x.y.z]` |
| 2 | `feat/TASK-007-reference-service` | feat(samples): add reference service and integration tests | TASK-007, TASK-005 | 248 + progress | Pass, 0 warnings | 2/2 pass with the template's `dotnet test --logger trx --collect` |
| 3 | `ci/TASK-008-pipeline-entrypoint` | ci: add pipeline entrypoint and package variables | TASK-008, TASK-009 (proposal) | see commit | n/a (YAML) | Validator-equivalent check PASS; mutated version base FAIL; patch applies to template copy |

## Tasks

| Task | Description | Docs | Status | Files | Tests | Blockers |
|---|---|---|---|---|---|---|
| TASK-001..004 | Decisions, access, token measurement (US-001) | SPEC-AUTH-001/002 | Blocked | - | - | External owners, tenants and Azure DevOps access |
| TASK-005 | Solution, projects and folders | SPEC-AUTH-001 §8 | In Progress | `ADAFSA.Sdk.Auth.slnx`, `global.json`, `nuget.config`, `src/*` | Locked restore, build | Unit, conformance and performance projects come with their first tests |
| TASK-006 | Shared build files | SPEC-AUTH-001, DP-26 | Completed | `Directory.Build.props/.targets`, `Directory.Packages.props`, `BannedSymbols.txt` | Pack TestKit: dependencies `[0.1.7]`, commit from env | - |
| TASK-007 | Reference service | SPEC-AUTH-001 AC-001-01 | Completed | `samples/ReferenceService/*`, `tests/ADAFSA.Sdk.Auth.IntegrationTests/*` | `ReferenceServiceTests` (minimal API + controller) | - |
| TASK-008 | Pipeline entrypoint and variables | SPEC-AUTH-001 §8, §11 | Completed | `build/azure-pipelines.yml`, `build/variables/package.yml`, `docs/pipeline.md` | Script mirroring `Validate-Pipelines.ps1` lines 286-334 | Compliance checklist items 1-5 not in baseline |
| TASK-009 | Validator change for the template | SPEC-AUTH-001 §24 | Blocked | `docs/template-change/TASK-009-Validate-Pipelines.patch` | `git apply --check` on a template copy | Template owners must review and merge |
| TASK-010 | Validation-only run | SPEC-AUTH-001 | Blocked | - | - | Needs Azure DevOps pipeline, branch policy and TASK-009 |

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
- xUnit v2 (2.9.3) with `xunit.runner.visualstudio` 3.1.5. xUnit v3 4.x runs on
  Microsoft.Testing.Platform, which the .NET 10 SDK refuses in the VSTest mode the template
  uses (`dotnet test --logger trx --collect:"XPlat Code Coverage"`).
- Integration tests use `Microsoft.AspNetCore.TestHost`, not `Mvc.Testing`: the latter adds
  ~35 packages to the lock file (PR over 400 lines). The sample exposes
  `ReferenceServiceApp.Build(args, configure)` instead of relying on `Program` discovery.
- Projects are added to the solution with their first tests, so each PR stays small.
- The `.git` folder was deleted once during the session; the repository was re-initialised
  on request and PR 1 re-committed.
- `owningTeam` is "Auth SDK team", the owner named in the specifications.
- The repository folder is `ADAFSA.SDK.IAM`; the template validator and DP-01 expect
  `ADAFSA.Sdk.Auth`. Name the Azure Repos repository `ADAFSA.Sdk.Auth`.
