# TASK-063 Handle DelegationRevoked

| Field | Value |
|---|---|
| ID | TASK-063 |
| Parent Story | [US-024](../Story.md) Cache grants and drop revoked ones |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Delegation` |
| Specifications | SPEC-AUTH-008 |
| Depends on | TASK-062 |

## Detailed Description

Event consumer through the Messaging adapter.

## Technical Implementation Steps

1. Create `DelegationRevokedConsumer.cs`.
2. Write a revoked-grant marker keyed by GrantId that lives at least `CacheSeconds` plus the longest resolver call.
3. Complete the message only after the marker write succeeded.
4. Check the marker before a cached grant is used.
5. Make repeated events harmless.

## Expected Output

Consumer and marker.

## Testing Requirements

Event before, during and after a resolver check; repeated event.

## Completion Criteria

A revoked grant is never used after the event was processed.
