# TASK-042 Scan for other places that set refusals

| Field | Value |
|---|---|
| ID | TASK-042 |
| Parent Story | [US-016](../Story.md) Answer refusals from one place |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.UnitTests` |
| Specifications | SPEC-AUTH-005 |
| Depends on | TASK-041 |

## Detailed Description

Keep one place for refusals.

## Technical Implementation Steps

1. Add a source test for status codes 401, 403 and 503 outside the `Errors/` folders of the two packages.
2. Add a sample violation.

## Expected Output

Scan test.

## Testing Requirements

The sample fails the scan.

## Completion Criteria

The test runs in the solution test run.
