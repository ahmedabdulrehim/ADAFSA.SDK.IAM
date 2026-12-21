# TASK-074 Implement the token check

| Field | Value |
|---|---|
| ID | TASK-074 |
| Parent Story | [US-028](../Story.md) Reject tokens issued before a revocation event |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Revocation`, AspNetCore package |
| Specifications | SPEC-AUTH-011 |
| Depends on | TASK-073 |

## Detailed Description

Add step 3 of the decision order.

## Technical Implementation Steps

1. Compare `iat` with the stored time without clock skew.
2. Refuse a token without `iat`.
3. Return reason `revoked`.
4. Skip everything if `Auth.Revocation.Enabled` is false.

## Expected Output

Check after mapping and before authorization.

## Testing Requirements

Before, at and after the event time; missing `iat`.

## Completion Criteria

VE-016 passes.
