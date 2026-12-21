# TASK-084 Implement token acquisition and cache

| Field | Value |
|---|---|
| ID | TASK-084 |
| Parent Story | [US-032](../Story.md) Call other services through named clients |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Outbound` |
| Specifications | SPEC-AUTH-012 |
| Depends on | TASK-083 |

## Detailed Description

The library chosen in US-031, with an in-process cache.

## Technical Implementation Steps

1. Create `TokenAcquirer.cs`.
2. Renew 5 minutes before expiry (DP-25).
3. Allow one running request per client and audience.
4. Use the token endpoint pipeline.
5. Drop a cached workload token when a downstream service answers 401, only for that token, only once, and at most once per client per minute.

## Expected Output

Cached workload tokens.

## Testing Requirements

100 parallel calls with an empty cache; renewal with a controlled clock; endpoint outage.

## Completion Criteria

One token request for 100 parallel calls.
