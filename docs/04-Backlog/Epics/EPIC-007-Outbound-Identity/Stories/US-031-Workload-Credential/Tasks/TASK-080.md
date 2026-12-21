# TASK-080 Compare the Microsoft libraries

| Field | Value |
|---|---|
| ID | TASK-080 |
| Parent Story | [US-031](../Story.md) Use a workload identity without secrets |
| Type | Decision |
| Projects or packages | Documentation only |
| Specifications | SPEC-AUTH-012 |
| Depends on | Stories US-007 |

## Detailed Description

DP-28 keeps Microsoft.Identity.Web out of the core. Confirm which needs it covers in the AspNetCore package before own code is written.

## Technical Implementation Steps

1. List what SPEC-AUTH-012 needs: federated assertion, on-behalf-of, cache, renewal, one call for parallel requests, use in workers.
2. Check each point for Microsoft.Identity.Web and for MSAL.
3. Record the choice and the gaps.

## Expected Output

Decision record in `docs/decisions/`.

## Testing Requirements

A small sample per needed point.

## Completion Criteria

Own token code is limited to the recorded gaps.
