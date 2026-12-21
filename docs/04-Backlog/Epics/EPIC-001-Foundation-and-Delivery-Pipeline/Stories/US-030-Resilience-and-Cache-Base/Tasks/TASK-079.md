# TASK-079 Implement the cache adapter

| Field | Value |
|---|---|
| ID | TASK-079 |
| Parent Story | [US-030](../Story.md) Control remote calls and caches |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Caching` |
| Specifications | SPEC-AUTH-013 |
| Depends on | Stories US-005 |

## Detailed Description

The only path to the Caching SDK.

## Technical Implementation Steps

1. Create `AuthSharedCache.cs` with typed methods for grants, revoked-grant markers, revocation times and event lag.
2. Offer no general write method.
3. Create an in-memory fake in the test kit.

## Expected Output

Adapter and fake.

## Testing Requirements

Unit tests for each entry type and for cache errors.

## Completion Criteria

A token cannot be passed to the adapter without changing its interface.
