# TASK-025 Test issuer separation

| Field | Value |
|---|---|
| ID | TASK-025 |
| Parent Story | [US-009](../Story.md) Trust several issuers at once |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-003 |
| Depends on | TASK-024 |

## Detailed Description

Prove that keys and audiences are not shared.

## Technical Implementation Steps

1. Start two test issuers.
2. Send the cross-key token.
3. Send a token of A with an audience that only B allows.

## Expected Output

Separation tests.

## Testing Requirements

Each case expects 401.

## Completion Criteria

All cases pass.
