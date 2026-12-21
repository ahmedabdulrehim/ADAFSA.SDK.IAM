# TASK-046 Test that network position grants nothing

| Field | Value |
|---|---|
| ID | TASK-046 |
| Parent Story | [US-017](../Story.md) Protect every endpoint by default |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-006, SPEC-AUTH-008 |
| Depends on | TASK-043 |

## Detailed Description

Simulate gateway, mesh and internal calls.

## Technical Implementation Steps

1. Call with forwarded-for, gateway and mesh identity headers but no token.
2. Call with a local address.
3. Compare with the normal refusal.

## Expected Output

Tests for SDK-AUTH-FR-023 and SDK-AUTH-FR-024.

## Testing Requirements

Every case expects the same 401.

## Completion Criteria

All cases pass.
