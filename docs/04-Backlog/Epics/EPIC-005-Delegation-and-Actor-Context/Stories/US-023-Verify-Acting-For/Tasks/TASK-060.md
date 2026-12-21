# TASK-060 Connect delegation to authorization

| Field | Value |
|---|---|
| ID | TASK-060 |
| Parent Story | [US-023](../Story.md) Verify who the user acts for |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Authorization` |
| Specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-013 |
| Depends on | TASK-059 |

## Detailed Description

Add step 9 of the decision order.

## Technical Implementation Steps

1. Run the check on every endpoint if the header is present, or if the permission requires it.
2. Map resolver errors, timeouts and a missing workload token to 503.
3. Replace the temporary `IDelegationCheck` of US-017 by the real check.
4. Replace the refusal in `DelegationRequirement.cs` by the real check.
5. Store the verified grant for US-025.
6. Add the row tests.

## Expected Output

Delegation check at step 9, with integration tests for every row.

## Testing Requirements

Integration tests for all rows of SPEC-AUTH-008 section 15. A request that fails at step 6 with the header causes no resolver call. Token endpoint down gives 503.

## Completion Criteria

VE-007 and VE-008 pass.
