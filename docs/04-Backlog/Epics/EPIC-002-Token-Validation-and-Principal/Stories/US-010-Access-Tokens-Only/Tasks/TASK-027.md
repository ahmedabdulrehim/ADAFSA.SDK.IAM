# TASK-027 Test other token types

| Field | Value |
|---|---|
| ID | TASK-027 |
| Parent Story | [US-010](../Story.md) Accept only access tokens |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-003 |
| Depends on | TASK-026 |

## Detailed Description

End-to-end proof with test tokens.

## Technical Implementation Steps

1. Send an ID token with the API audience.
2. Send a token of a TAMM-like issuer that is not configured.
3. Send an application token without roles.

## Expected Output

Three integration tests.

## Testing Requirements

Expect 401, 401 and accepted.

## Completion Criteria

All cases pass.
