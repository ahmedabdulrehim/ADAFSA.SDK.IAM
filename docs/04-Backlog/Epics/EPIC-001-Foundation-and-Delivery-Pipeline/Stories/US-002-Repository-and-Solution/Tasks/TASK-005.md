# TASK-005 Create solution, projects and folders

| Field | Value |
|---|---|
| ID | TASK-005 |
| Parent Story | [US-002](../Story.md) Create the repository and solution |
| Type | Implementation |
| Projects or packages | All projects |
| Specifications | SPEC-AUTH-001 |
| Depends on | Stories US-001 |

## Detailed Description

Create the eight projects listed in SPEC-AUTH-001 section 8.

## Technical Implementation Steps

1. Create `global.json` with the SDK version of DP-26 and `nuget.config` without credentials.
2. Check that NuGet audit still gets vulnerability data when restore uses the internal feed; add an audit source if it does not.
3. Create `ADAFSA.Sdk.Auth.slnx` with the projects under `src/`, `tests/` and `samples/`.
4. Set project references: AspNetCore to core; TestKit to both.
5. Mark tests and sample as not packable.

## Expected Output

A solution with three packable and five other projects.

## Testing Requirements

Build on Windows and on the Ubuntu image used by the template.

## Completion Criteria

The solution builds on both systems.
