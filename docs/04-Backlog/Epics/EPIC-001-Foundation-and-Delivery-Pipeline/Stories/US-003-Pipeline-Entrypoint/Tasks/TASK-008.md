# TASK-008 Add pipeline entrypoint and variables

| Field | Value |
|---|---|
| ID | TASK-008 |
| Parent Story | [US-003](../Story.md) Connect the shared pipeline template |
| Type | CI/CD |
| Projects or packages | `build/` |
| Specifications | SPEC-AUTH-001 |
| Depends on | Stories US-002 |

## Detailed Description

Create the two files that every SDK needs.

## Technical Implementation Steps

1. Create `build/azure-pipelines.yml` that extends `sdk-package.yml@adafsaPipelines`, with the repository resource `ADAFSA Project/ADAFSA.Sdk.Templates` at `refs/heads/main` under the alias `adafsaPipelines`, and lists the three packages.
2. Add the parameters `publishPackages` (default `true`) and `publishFeed` (default the `adafsa-sdk` feed address given in Validate-Pipelines.ps1 lines 301 to 306) and forward both.
3. Include `variables/package.yml`, written as a `variables:` list with `name` before `value`, with `sdkPackageId` `ADAFSA.Sdk.Auth`, `owningTeam`, `supportContact` exactly `platform@adafsa.gov` and `versionMajorMinor` 0.1.
4. Set `trigger: batch: true` on `main`; add no `pr:` block and no `name:`, because the template sets the build number and branch policy starts pull request runs.

## Expected Output

Two YAML files.

## Testing Requirements

Compare both files with compliance checklist items 1 to 5.

## Completion Criteria

Items 1 to 5 pass.
