# TASK-045 Refuse unchecked acting-for headers

| Field | Value |
|---|---|
| ID | TASK-045 |
| Parent Story | [US-017](../Story.md) Protect every endpoint by default |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-006, SPEC-AUTH-008 |
| Depends on | TASK-043 |

## Detailed Description

Until US-023 can check the context, every request that carries the header is refused.

## Technical Implementation Steps

1. Add the check at step 9 of the decision order, so that it runs only after steps 1 to 8 passed, on every endpoint, with or without a marker.
2. Apply it whatever the value of `Auth.Delegation.Enabled`.
3. The caller receives 403 `AUTH_DELEGATION_DENIED`.
4. Offer it as the internal interface `IDelegationCheck`, which US-023 replaces.

## Expected Output

`UncheckedDelegationRefusal.cs` behind `IDelegationCheck`, with integration tests.

## Testing Requirements

Send the header to an unmarked endpoint and to one with a marker. Send the header without a token: the answer is 401.

## Completion Criteria

Every request with the acting-for header receives 403 `AUTH_DELEGATION_DENIED` after steps 1 to 8 pass.
