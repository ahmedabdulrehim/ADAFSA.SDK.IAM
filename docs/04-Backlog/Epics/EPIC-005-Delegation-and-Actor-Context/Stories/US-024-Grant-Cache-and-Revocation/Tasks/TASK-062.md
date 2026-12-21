# TASK-062 Implement the grant cache

| Field | Value |
|---|---|
| ID | TASK-062 |
| Parent Story | [US-024](../Story.md) Cache grants and drop revoked ones |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Delegation` |
| Specifications | SPEC-AUTH-008 |
| Depends on | Stories US-023 |

## Detailed Description

Cache entries through the adapter of US-030.

## Technical Implementation Steps

1. Create `GrantCache.cs` with key subject, type, party and permission.
2. Set the lifetime to the earlier of `CacheSeconds` and ValidUntil.
3. Do not store refusals.
4. Ask the resolver if the cache fails.
5. Limit parallel resolver calls through the concurrency limit of the resolver pipeline.

## Expected Output

Grant cache.

## Testing Requirements

Unit tests for key, lifetime, refusal and cache failure, with a controlled clock. Cache down with 100 parallel requests: resolver calls stay within the limit.

## Completion Criteria

All rules of DP-11 are covered.
