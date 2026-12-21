# TASK-037 Test application callers

| Field | Value |
|---|---|
| ID | TASK-037 |
| Parent Story | [US-014](../Story.md) Recognise services and external systems |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-004 |
| Depends on | TASK-036 |

## Detailed Description

Prove each caller kind end to end.

## Technical Implementation Steps

1. Issue test tokens for a workload, an external client, a channel client and an unknown client.
2. Check type and response.

## Expected Output

Integration tests.

## Testing Requirements

Expect three accepted types and one 401.

## Completion Criteria

All cases pass.
