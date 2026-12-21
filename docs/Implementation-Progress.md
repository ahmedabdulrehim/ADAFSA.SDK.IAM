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
| TASK-005 | Solution, projects and folders | SPEC-AUTH-001 §8 | Implemented | `ADAFSA.Sdk.Auth.slnx`, `global.json`, `nuget.config`, `src/*` | Locked restore, build | Unit, conformance and performance projects come with their first tests |
| TASK-006 | Shared build files | SPEC-AUTH-001, DP-26 | Completed | `Directory.Build.props/.targets`, `Directory.Packages.props`, `BannedSymbols.txt` | Pack TestKit: dependencies `[0.1.7]`, commit from env | - |
| TASK-007 | Reference service | SPEC-AUTH-001 AC-001-01 | Completed | `samples/ReferenceService/*`, `tests/ADAFSA.Sdk.Auth.IntegrationTests/*` | `ReferenceServiceTests` (minimal API + controller) | - |
| TASK-008 | Pipeline entrypoint and variables | SPEC-AUTH-001 §8, §11 | Completed | `build/azure-pipelines.yml`, `build/variables/package.yml`, `docs/pipeline.md` | Script mirroring `Validate-Pipelines.ps1` lines 286-334 | Compliance checklist items 1-5 not in baseline |
| TASK-009 | Validator change for the template | SPEC-AUTH-001 §24 | Blocked | `docs/template-change/TASK-009-Validate-Pipelines.patch` | `git apply --check` on a template copy | Template owners must review and merge |
| TASK-010 | Validation-only run | SPEC-AUTH-001 | Blocked | - | - | Needs Azure DevOps pipeline, branch policy and TASK-009 |
| TASK-011 | Public API snapshots | SPEC-AUTH-001, DP-27 | Completed (PR-011) | `src/*/PublicApi.approved.txt`, `PublicApiTests.cs` | Making a public member internal fails the snapshot | - |
| TASK-012 | Forbidden dependencies | SPEC-AUTH-001 §9, §16 | Completed (PR-012) | `Gates/DependencyRules.cs`, `DependencyGateTests.cs` | Adding Microsoft.Graph.Core fails 3 tests | - |
| TASK-013 | Banned blocking calls, own token code | SPEC-AUTH-013, TPL-15 | Completed (PR-013) | `BannedSymbols.txt`, `Gates/SourceScanRules.cs` | Probe with `.Result`, `Wait()`, `GetResult()` gives 3 RS0030 | - |
| TASK-014 | Settings model | SPEC-AUTH-002 §11 | Completed (PR-004, PR-005) | `src/ADAFSA.Sdk.Auth/Configuration/*Options.cs`, `AuthConfiguration.cs` | `AuthOptionsBindingTests` | - |
| TASK-015 | Settings validator | SPEC-AUTH-002 §14 | Completed (PR-006) | `AuthOptionsValidator.cs`, `AuthConfigurationException.cs`, `IAuthOptionsRule.cs` | `AuthOptionsValidatorTests` (1 pass + 1 fail per rule) | - |
| TASK-016 | Settings reference | SPEC-AUTH-002 | Completed (PR-010) | `docs/configuration.md` | `ConfigurationDocumentTests` | - |
| TASK-017 | Environment guard | SPEC-AUTH-002, DP-07, DP-22 | Completed (PR-007) | `EnvironmentGuard.cs` | 112-case matrix | Acceptance waits for OQ-19 |
| TASK-018 | Guard with a running host | SPEC-AUTH-002 | Completed (PR-009) | `WebHostTests.cs` | Protected names stop before start; DR starts | - |
| TASK-019 | Registration methods | SPEC-AUTH-002 §10 | Completed (PR-008, PR-009) | `AuthCoreServiceCollectionExtensions.cs`, `AuthServiceCollectionExtensions.cs`, `AuthApplicationBuilderExtensions.cs` | Repeat, missing call, order | Names wait for OQ-01 |
| TASK-020 | Reference service and worker test | SPEC-AUTH-002 | Completed (PR-008, PR-009) | `samples/ReferenceService`, `WorkerHostTests.cs` | Worker and web host tests | - |
| TASK-091 | Telemetry facade | SPEC-AUTH-014 | Completed (PR-014, PR-015, PR-017) | `src/ADAFSA.Sdk.Auth/Telemetry/*` | `AuthTelemetryTests`, `TelemetryNamesTests` (names match SPEC-AUTH-014 §11; failing logger does not throw) | Correlation ID waits for OQ-03 |
| TASK-092 | Scan for direct telemetry use | SPEC-AUTH-014 | Completed (PR-016) | `AuthTelemetryFactory.cs`, `SourceScanRules.TelemetryOnlyThroughFacade` | 4 sample violations fail | - |
| TASK-100 | Test issuer | SPEC-AUTH-015 | Completed (PR-018) | `src/ADAFSA.Sdk.Auth.TestKit/TestIssuer.cs`, `UdpAuthTestKit.cs` | Microsoft `ConfigurationManager` reads metadata and keys; rollover; outage | - |
| TASK-101 | Token and principal builders | SPEC-AUTH-015, SPEC-AUTH-003 §11 | Completed (PR-019, PR-020) | `TestTokenBuilder.cs`, `TestPrincipalBuilder.cs` | One broken token per reason category; impossible combinations refused | Level claims wait for OQ-17 (TASK-004) |
| TASK-041 | Outcome model and writer | SPEC-AUTH-005 | Implemented (PR-021, PR-022) | `src/ADAFSA.Sdk.Auth.AspNetCore/Errors/*` | Per outcome: status, code, header, body; 403 names no role | JwtBearer events connect in EPIC-002; envelope waits for OQ-03 |
| TASK-042 | Scan for other refusals | SPEC-AUTH-005 | Completed (PR-022) | `SourceScanRules.RefusalsOnlyFromErrors` | 6 sample violations fail | - |
| TASK-078 | Resilience pipelines | SPEC-AUTH-013 | Implemented (PR-023, PR-024) | `src/ADAFSA.Sdk.Auth/Resilience/AuthResiliencePipelines.cs` | Open, half-open, closed, retry, timeout, cancellation, limiter (controlled clock) | Acceptance blocked by OQ-25 |
| TASK-079 | Cache adapter | SPEC-AUTH-013 | Implemented (PR-025, PR-026) | `src/ADAFSA.Sdk.Auth/Caching/AuthSharedCache.cs`, `TestKit/TestSharedCache.cs` | Each entry type, cache errors, key escaping, interface check | Caching SDK contract (OQ-02) |

## EPIC-001 status

All EPIC-001 stories have code and tests except US-001, whose tasks are external. "Implemented"
means the code is done but acceptance waits for an open question.

| Story | Status | Waiting for |
|---|---|---|
| US-001 Decisions and access | Blocked | External owners |
| US-002 Repository and solution | Implemented | Conformance and performance test projects arrive with EPIC-009 |
| US-003 Pipeline entrypoint | Blocked | TASK-009 (template owners), TASK-010 (Azure DevOps) |
| US-004 Dependency and API gates | Completed | - |
| US-005 Settings and validation | Completed | - |
| US-006 Environment guard | Completed | Acceptance: OQ-19 |
| US-007 Service registration | Completed | Names: OQ-01 |
| US-016 Uniform error responses | Implemented | OQ-03 (envelope, correlation ID) |
| US-030 Resilience and cache base | Implemented | OQ-25 (values), OQ-02 (Caching SDK) |
| US-035 Safe telemetry base | Completed | OQ-03 (correlation ID) |
| US-039 Test issuer | Completed | OQ-17 (level claims) |

Work stops here, as requested. EPIC-002 has not started.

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
- Telemetry span names (`udp.auth.validation` and others) are proposals; SPEC-AUTH-014 names the
  spans but not their strings.
- `AuthReason` holds the ten validation categories of SPEC-AUTH-003 §11; labels are snake case.
- IdentityModel 8.25 reports a refused algorithm as `SecurityTokenInvalidSignatureException`.
  The EPIC-002 failure classifier must read the token header to report `algorithm`.
- `Microsoft.Bcl.Cryptography` is pinned to 10.0.16 in the test kit over the vulnerable 10.0.2
  that IdentityModel brings (GHSA-jhxf-6qff-p2jg). The same advisory covers .NET runtimes before
  10.0.16; build agents and services need 10.0.16 or later.
- The test principal carries raw Entra profile claims until claims mapping exists (EPIC-002).
- Refusals carry `Cache-Control: no-store` (not in SPEC-AUTH-005; keeps one caller's refusal
  out of shared caches). `acr_values` carries the SDK level name until OQ-17 is answered.
- Correlation ID: the request's trace ID, or `HttpContext.TraceIdentifier` without a trace
  (OQ-03). Body and log record carry the same value.
- Resilience (OQ-25): only policy `Custom`; an unset value leaves its strategy out; a breaker
  needs both ratio and break time. Polly's minimum throughput (100) and sampling window (30 s)
  are library defaults that `Auth:Resilience` does not expose. OQ-25 should name them.
- Polly.Core and Polly.RateLimiting, not Microsoft.Extensions.Resilience: the same engine
  without the telemetry and DI packages.
- Shared cache over `IDistributedCache` until the Caching SDK contract is known (OQ-02, DP-02).
  The adapter keeps the latest revocation time per subject; the DP-09 "recent set" load waits
  for the revocation story.
