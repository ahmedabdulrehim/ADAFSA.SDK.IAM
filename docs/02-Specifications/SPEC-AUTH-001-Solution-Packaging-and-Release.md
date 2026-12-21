# SPEC-AUTH-001 Solution, packaging and release

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-001

## 2. Feature Name

Solution, packaging and release

## 3. Purpose

Define the repository, projects, packages and pipeline that carry the Auth SDK from source code to the internal package feed.

## 4. Business Context

Every UDP backend service takes the SDK as a NuGet package. ADAFSA already builds its SDKs through one shared pipeline template. Following it gives the Auth SDK the same checks and evidence as the other SDKs.

## 5. Scope

### In scope

- Repository layout, solution, projects and build files.
- Package identities, version rules and public API snapshots.
- Pipeline entrypoint and the change needed in the template validator.
- Dependency rules: allowed, forbidden and scanned.
- Release evidence and the open signing step.
- A preview release for pilot teams (US-045).

### Out of scope

- Changes to `sdk-package.yml` itself. The template owners decide those.
- The signing service (OQ-22).
- Deployment of services that use the SDK.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-036 | Must | The SDK shall not call Microsoft Graph. Where a service needs profile data beyond the principal, it shall use the Identity Integration API. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-005 | Must | The SDK shall target the .NET 10 LTS runtime and support ASP.NET Core minimal APIs and controllers. |
| SDK-AUTH-NFR-006 | Must | The SDK shall follow semantic versioning and the deprecation and transition rules of the Common SRS, and shall be published to the internal Azure Artifacts feed. |
| SDK-AUTH-SEC-005 | Must | SDK dependencies shall be scanned for known vulnerabilities in the build pipeline, and critical findings shall block release. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| `ADAFSA.Sdk.Auth.slnx` | Lists every packable and test project (TPL-07) |
| `Directory.Build.props` | Shared compile settings and package metadata read from environment variables (TPL-I7) |
| `Directory.Build.targets` | Coverage collector for test projects, banned symbols for packable projects, exact family versions at pack time (TPL-14, TPL-15, TPL-17) |
| `build/variables/package.yml` | `sdkPackageId`, `owningTeam`, `supportContact`, `versionMajorMinor` (TPL-04) |
| `build/azure-pipelines.yml` | Extends `sdk-package.yml@adafsaPipelines` and lists three packages (TPL-02, TPL-05 to 07) |
| `PublicApi.approved.txt` per package | Approved public surface (TPL-12) |

Projects:

| Project | Kind |
|---|---|
| `src/ADAFSA.Sdk.Auth` | Package |
| `src/ADAFSA.Sdk.Auth.AspNetCore` | Package |
| `src/ADAFSA.Sdk.Auth.TestKit` | Package |
| `tests/ADAFSA.Sdk.Auth.UnitTests` | Unit tests and API snapshots |
| `tests/ADAFSA.Sdk.Auth.IntegrationTests` | In-process service tests |
| `tests/ADAFSA.Sdk.Auth.ConformanceTests` | Second-issuer suite |
| `tests/ADAFSA.Sdk.Auth.PerformanceTests` | Latency measurement. A console application, not a test project, so the template's test run does not start it (DP-26) |
| `samples/ReferenceService` | Not packable; used by tests and the guide |

## 9. Architecture Interactions

The pipeline order is fixed by the template: Build, Scan, Publish. The SDK repository contributes only its entrypoint, variables and projects.

`ADAFSA.Sdk.Auth.AspNetCore` references the core. `ADAFSA.Sdk.Auth.TestKit` references both. The core references no other package of the family.

## 10. Public API Contracts

This specification adds no types. It sets the rule that a public type or member exists only if it is in the approved snapshot of its package.

## 11. Data Contracts

Package list passed to the template:

| id | project |
|---|---|
| `ADAFSA.Sdk.Auth` | `src/ADAFSA.Sdk.Auth/ADAFSA.Sdk.Auth.csproj` |
| `ADAFSA.Sdk.Auth.AspNetCore` | `src/ADAFSA.Sdk.Auth.AspNetCore/ADAFSA.Sdk.Auth.AspNetCore.csproj` |
| `ADAFSA.Sdk.Auth.TestKit` | `src/ADAFSA.Sdk.Auth.TestKit/ADAFSA.Sdk.Auth.TestKit.csproj` |

Each `project` value must equal the `Path` attribute of the project in the `.slnx` file exactly, as text (Validate-Pipelines.ps1 line 329).

## 12. Security Requirements

- Critical vulnerability findings block release. The template does not enforce this by itself (TCN-16). `Directory.Build.props` switches on NuGet audit for direct and transitive packages and turns critical findings into errors. The template's Scan stage runs Microsoft Security DevOps on code and artifacts. The template does not list its tools, so TASK-010 records what it checks.
- No package may reference Microsoft Graph, directly or through another package.
- No secrets in configuration files or pipeline parameters (TPL-22).
- Release notes must say that packages are unsigned until OQ-22 is closed (TPL-25).

## 13. Authorization Requirements

Not applicable at run time. Publishing needs approval of the `adafsa-nuget` environment (TPL-21).

## 14. Validation Rules

- Version base is `0.1` until the API is approved as stable (TPL-04). The first complete version uses `0.2` (DP-27).
- Removing a public member needs a higher major version (TPL-12). Until the stability decision, snapshots only grow: a changed signature adds a new member and marks the old one obsolete (DP-27, OQ-40).
- Locked restore must pass (TPL-09).
- A preview goes through the same pipeline. Its package description and release notes say "preview, not for production". The release notes list the missing features and interim rules, and state that the packages are unsigned and that application tokens are refused until OQ-05 is answered (DP-21). Builds on `main` get the version `0.1.<counter>` (sdk-package.yml lines 64 to 67), so the version alone does not mark a preview. After the first publication, every run on `main` waits for approval in the Publish stage; the approver rejects runs that are not meant for release, and their numbers are skipped.

## 15. Error Handling

A failed check stops the pipeline. If a push fails after some packages were published, retry the Publish stage of the same run. Do not build again for the same version (TCN-03).

## 16. Edge Cases

- A packable project missing from the package list is not shipped. The template does not compare both, so the dependency gate of US-004 does (TASK-012).
- The template accepts `[x.y.z]` only. A normal project reference produces `x.y.z` and fails verification.
- A new transitive Graph dependency can arrive through an update of a Microsoft package.

## 17. Dependencies

- Needs: no other specification
- Needed by: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-001-01 | SDK-AUTH-NFR-005 | All packages target `net10.0`, and the reference service runs a minimal API endpoint and a controller action. |
| AC-001-02 | SDK-AUTH-NFR-006 | A run on `main` produces three packages with the same version and publishes them to `adafsa-sdk` after approval. |
| AC-001-03 | SDK-AUTH-NFR-006 | A pull request that removes a public member without a higher major version fails. |
| AC-001-04 | SDK-AUTH-SEC-005 | A dependency with a known critical vulnerability stops the pipeline before Publish. |
| AC-001-05 | SDK-AUTH-FR-036 | No lock file of a packable project contains a `Microsoft.Graph` package. |
| AC-001-06 | SDK-AUTH-NFR-006 | Dependencies between the three packages are written as `[x.y.z]`, and the template's verification step passes. |
| AC-001-07 | SDK-AUTH-NFR-006 | A preview package says "preview, not for production" in its description and release notes, and the release notes list the missing features, the interim rules and the unsigned status. |

## 19. Unit Testing Scenarios

- API snapshot of each package equals its approved file.
- Dependency test reads the lock files and fails on a forbidden package.

## 20. Integration Testing Scenarios

- `Validate-Pipelines.ps1 -SdkRoot` passes with the Auth SDK included.
- A validation-only pipeline run completes Build and Scan.

## 21. Negative Testing Scenarios

- Add a Graph reference on a branch: the dependency test fails.
- Remove a public method on a branch: the API gate fails.
- Pack with a normal project reference: package verification fails.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-036 (p. 40), SDK-AUTH-NFR-005 (p. 44), SDK-AUTH-NFR-006 (p. 44), SDK-AUTH-SEC-005 (p. 45) |
| SDK share of Part A | - |
| Validation and error rules | - |
| Design proposals used | DP-01, DP-19, DP-20, DP-21, DP-26, DP-27 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-03 | Common SRS content | Blocks the error contract | Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version. |
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-22 | Package signing | Blocks production release | Publish unsigned for internal use only. |
| OQ-40 | Public API changes in version 0.x | Before API stability | Snapshots only grow until the stability decision (DP-27). |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| One package for everything | SRS 15 asks for separate core, ASP.NET Core and test kit packages. The test issuer would also reach production |
| A separate repository per package | The template verifies a family inside one build; separate versions would break TPL-17 |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| The template validator does not list this SDK and rejects version increases and a release tag (TCN-07, TCN-15) | Failure | Pull request to the template owners in US-003 | R-04 |
| Packages are unsigned | Security | No production use before OQ-22 | R-03 |
| A Microsoft package update brings in Microsoft Graph | Security | Lock-file dependency test in every build | - |
