# TASK-059 Implement the default resolver

| Field | Value |
|---|---|
| ID | TASK-059 |
| Parent Story | [US-023](../Story.md) Verify who the user acts for |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Delegation` |
| Specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-013 |
| Depends on | TASK-058 |

## Detailed Description

HTTP client for the Delegation Service.

## Technical Implementation Steps

1. Create `HttpDelegationResolver.cs` with the contract from OQ-11.
2. Send the workload token.
3. Use the resolver pipeline of US-030.
4. Check that party, permission and validity in the answer fit the query.

## Expected Output

`HttpDelegationResolver.cs` with tests against the fake service.

## Testing Requirements

Tests with a fake service: grant, refusal, timeout, broken answer and grant for another party.

## Completion Criteria

Every technical failure gives 503 and never access.
