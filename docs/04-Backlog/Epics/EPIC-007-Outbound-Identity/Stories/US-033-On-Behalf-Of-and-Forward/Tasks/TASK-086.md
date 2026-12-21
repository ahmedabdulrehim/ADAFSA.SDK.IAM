# TASK-086 Prove the exchange in both tenants

| Field | Value |
|---|---|
| ID | TASK-086 |
| Parent Story | [US-033](../Story.md) Call other services for the user |
| Type | Security |
| Projects or packages | DEV and TEST tenants |
| Specifications | SPEC-AUTH-012 |
| Depends on | Stories US-032 |

## Detailed Description

A short technical test before the implementation.

## Technical Implementation Steps

1. Register the reference service in the staff and the customer tenant.
2. Exchange a user token with the federated assertion in each tenant.
3. Record what works and which settings are needed.
4. Update DP-15 and SPEC-AUTH-012.

## Expected Output

Test report in `docs/decisions/`.

## Testing Requirements

Manual test with real test tenants.

## Completion Criteria

OQ-35 can be decided with the result.
