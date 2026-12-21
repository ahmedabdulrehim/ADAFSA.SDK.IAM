# TASK-012 Check forbidden dependencies

| Field | Value |
|---|---|
| ID | TASK-012 |
| Parent Story | [US-004](../Story.md) Stop unwanted dependencies and API breaks |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.UnitTests` |
| Specifications | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-013 |
| Depends on | Stories US-002 |

## Detailed Description

Read the lock files and compare with a list of forbidden packages.

## Technical Implementation Steps

1. Read each `packages.lock.json` of the packable projects.
2. Fail on any `Microsoft.Graph*` package, direct or transitive.
3. Fail if core or AspNetCore references the test kit.
4. Fail if core references ASP.NET Core or Microsoft.Identity.Web.
5. Fail if a packable project of the `.slnx` is missing from the package list of the entrypoint, or the other way round.

## Expected Output

A dependency test.

## Testing Requirements

Test data with a forbidden transitive package fails.

## Completion Criteria

All four rules have a failing example.
