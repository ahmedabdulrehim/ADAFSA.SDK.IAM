# TASK-018 Test the guard with a running host

| Field | Value |
|---|---|
| ID | TASK-018 |
| Parent Story | [US-006](../Story.md) Refuse test issuers in protected environments |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-002 |
| Depends on | TASK-017 |

## Detailed Description

Prove that the host does not accept traffic when the guard fails.

## Technical Implementation Steps

1. Start the reference service with each protected name.
2. Check that it stops before the port opens.
3. Start with DR settings and production issuers.

## Expected Output

Integration tests for VE-012 and VE-013.

## Testing Requirements

Run in the normal solution test run.

## Completion Criteria

All cases pass.
