# TASK-029 Track the key state

| Field | Value |
|---|---|
| ID | TASK-029 |
| Parent Story | [US-011](../Story.md) Survive key changes and issuer outages |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Validation` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | TASK-028 |

## Detailed Description

The four states of SRS Figure 8.

## Technical Implementation Steps

1. Create `IssuerKeyState.cs` with not loaded, fresh, stale and expired.
2. Update it from each refresh result.
3. Use `TimeProvider` for all times.
4. Return dependency unavailable when not loaded or expired.

## Expected Output

Key state per issuer, readable by the health check.

## Testing Requirements

Unit tests for each transition with a controlled clock.

## Completion Criteria

All transitions of Figure 8 are covered.
