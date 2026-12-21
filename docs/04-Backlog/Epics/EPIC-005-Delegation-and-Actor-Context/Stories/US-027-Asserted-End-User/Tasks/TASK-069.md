# TASK-069 Implement trust gate and model

| Field | Value |
|---|---|
| ID | TASK-069 |
| Parent Story | [US-027](../Story.md) Accept end-users named by TAMM |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth/AssertedUser` |
| Specifications | SPEC-AUTH-010 |
| Depends on | Stories US-014, US-017 |

## Detailed Description

The part that does not depend on the transport.

## Technical Implementation Steps

1. Create `AssertedUser.cs` and `AssertedUserTrustGate.cs`.
2. Compare ClientId with `Auth.AssertedUser.TrustedClients`.
3. Refuse assertions from users, services and unlisted clients.
4. Map the TAMM level.

## Expected Output

Gate and model behind an internal reader interface.

## Testing Requirements

Empty list, listed client, unlisted client and each level.

## Completion Criteria

With default settings every assertion is refused.
