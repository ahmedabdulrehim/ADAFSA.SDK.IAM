# TASK-064 Test revocation end to end

| Field | Value |
|---|---|
| ID | TASK-064 |
| Parent Story | [US-024](../Story.md) Cache grants and drop revoked ones |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-008 |
| Depends on | TASK-063 |

## Detailed Description

Two service instances with a shared fake cache.

## Technical Implementation Steps

1. Use a grant in both instances.
2. Publish the event once.
3. Send the next request to each instance.

## Expected Output

Integration test for FR-041.

## Testing Requirements

Count resolver calls.

## Completion Criteria

Both instances ask the resolver again.
