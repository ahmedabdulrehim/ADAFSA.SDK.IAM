# Implementation Progress

Baseline: `docs/` (plan, backlog, specifications), `UDP Engineering Workflow Standard.pdf`,
template `ADAFSA.Sdk.Templates`. Statuses: Not Started, In Progress, Implemented, Tested,
Completed, Blocked. "Completed" here means built and tested locally; the Definition of Done
also needs two reviewers and a green pipeline run, which happen outside this workspace.

## Pull requests

PRs are local branches `feature/NNN-<name>`, each stacked on the previous one. Sizes, build and
test results per PR are in `PR-STACK.md` and `PRs/PR-NNN.md` (local, not committed).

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
| TASK-014 | Settings model | SPEC-AUTH-002 §11 | Completed (PR-004, PR-005) | `src/ADAFSA.Sdk.Auth/Configuration/*Options.cs`, `AuthConfiguration.cs` | `AuthOptionsBindingTests` | - |
| TASK-015 | Settings validator | SPEC-AUTH-002 §14 | Completed (PR-006) | `AuthOptionsValidator.cs`, `AuthConfigurationException.cs`, `IAuthOptionsRule.cs` | `AuthOptionsValidatorTests` (1 pass + 1 fail per rule) | - |
| TASK-016 | Settings reference | SPEC-AUTH-002 | Completed (PR-010) | `docs/configuration.md` | `ConfigurationDocumentTests` | - |
| TASK-017 | Environment guard | SPEC-AUTH-002, DP-07, DP-22 | Completed (PR-007) | `EnvironmentGuard.cs` | 112-case matrix | Acceptance waits for OQ-19 |
| TASK-018 | Guard with a running host | SPEC-AUTH-002 | Completed (PR-009) | `WebHostTests.cs` | Protected names stop before start; DR starts | - |
| TASK-019 | Registration methods | SPEC-AUTH-002 §10 | Completed (PR-008, PR-009) | `AuthCoreServiceCollectionExtensions.cs`, `AuthServiceCollectionExtensions.cs`, `AuthApplicationBuilderExtensions.cs` | Repeat, missing call, order | Names wait for OQ-01 |
| TASK-020 | Reference service and worker test | SPEC-AUTH-002 | Completed (PR-008, PR-009) | `samples/ReferenceService`, `WorkerHostTests.cs` | Worker and web host tests | - |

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
- Built-in profile names `EntraWorkforce` and `EntraCustomer` (not named in the specs).
- Environment class allows DEV, TEST and PROD only; anything else stops start-up.
- `Development` is a protected environment name (DP-07). Hosts set `DEV` or `TEST` to use the
  test issuer.
- The registration throws `AuthConfigurationException` from the options validator, so the host
  gets one exception with every error, not an `OptionsValidationException`.
- The `.git` folder was deleted once during the session; the repository was re-initialised
  on request and PR 1 re-committed.
- `owningTeam` is "Auth SDK team", the owner named in the specifications.
- The repository folder is `ADAFSA.SDK.IAM`; the template validator and DP-01 expect
  `ADAFSA.Sdk.Auth`. Name the Azure Repos repository `ADAFSA.Sdk.Auth`.
