# TASK-071 Test that assertions give no rights

| Field | Value |
|---|---|
| ID | TASK-071 |
| Parent Story | [US-027](../Story.md) Accept end-users named by TAMM |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-010 |
| Depends on | TASK-070 |

## Detailed Description

The named person must not raise the caller's rights.

## Technical Implementation Steps

1. Call a permission that needs Verified with a Verified asserted person.
2. Call a permission that needs a user role.
3. Check the log of a refused assertion.

## Expected Output

Negative tests.

## Testing Requirements

Expect 403 in both cases.

## Completion Criteria

VE-014 is covered.
