# Pipeline

The Auth SDK is built by the shared template `sdk-package.yml` in
`ADAFSA Project/ADAFSA.Sdk.Templates` (SPEC-AUTH-001). This repository supplies only:

| File | Content |
|---|---|
| `build/azure-pipelines.yml` | Extends `sdk-package.yml@adafsaPipelines` (template `main` during testing), passes the solution and the three packages, and forwards `publishPackages` (default `true`) and `publishFeed` (default the `adafsa-sdk` feed). |
| `build/variables/package.yml` | `sdkPackageId`, `owningTeam`, `supportContact`, `versionMajorMinor` (`0.1`). |

The template runs Build (locked restore, API gate on pull requests, build, tests with coverage,
pack, package verification, SBOM), Scan and, on `main` after approval of `adafsa-nuget`,
Publish. Versions are `0.1.<counter>` on `main` and `0.1.<counter>-ci.<BuildId>` elsewhere.
Nobody sets a version by hand.

Pull request runs come from the `main` branch policy (build validation), not from a `pr:` block.
For a validation-only run, queue the pipeline with `publishPackages: false`.

## Open work outside this repository

| Task | What | Who |
|---|---|---|
| TASK-009 | The template validator knows only six SDKs, one package each (two for Messaging), version base `0.1` and template `main`. [`template-change/TASK-009-Validate-Pipelines.patch`](template-change/TASK-009-Validate-Pipelines.patch) adds `Auth` with three packages, any numeric version base and a protected release tag. | Template owners |
| TASK-010 | Create the pipeline definition (Existing Azure Pipelines YAML file, `main`, `/build/azure-pipelines.yml`), add it as required build validation on `main`, then complete a validation-only `main` run and a policy-triggered pull request run. | Azure DevOps project admin |

The validator expects the repository folder `ADAFSA.Sdk.Auth` next to the other SDKs (DP-01).
