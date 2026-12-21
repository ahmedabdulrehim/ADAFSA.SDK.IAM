# TASK-006 Add shared build files

| Field | Value |
|---|---|
| ID | TASK-006 |
| Parent Story | [US-002](../Story.md) Create the repository and solution |
| Type | CI/CD |
| Projects or packages | `Directory.Build.props`, `Directory.Build.targets` |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-005 |

## Detailed Description

Put common settings in one place, as the template expects.

## Technical Implementation Steps

1. In `Directory.Build.props` set `net10.0`, nullable, warnings as errors, symbols and package metadata from environment variables.
2. Enable lock files and NuGet audit for direct and transitive packages; NU1904 (critical) is an error, NU1901 to NU1903 stay warnings.
3. Map the environment variables `PackageOwningTeam`, `PackageSupportContact`, `RepositoryUrl`, `RepositoryCommit` and `BuildPipelineUrl` to package properties, so that the nuspec commit equals the build commit.
4. In `Directory.Build.targets` add one `coverlet.collector` reference under `'$(IsTestProject)' == 'true'` with `PrivateAssets="all"`, the banned-API analyzer and `BannedSymbols.txt` as `AdditionalFiles` under `'$(IsPackable)' == 'true'` (DP-26), and the pack target that writes `[x.y.z]` for family packages.
5. Commit all `packages.lock.json` files.

## Expected Output

Build files and lock files.

## Testing Requirements

Run a locked restore. Pack and read the dependency versions in the `.nuspec`.

## Completion Criteria

Family versions are exact and locked restore passes.
