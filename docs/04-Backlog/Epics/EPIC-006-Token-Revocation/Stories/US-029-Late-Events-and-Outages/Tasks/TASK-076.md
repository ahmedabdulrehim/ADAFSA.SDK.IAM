# TASK-076 Implement the lag and outage signals

| Field | Value |
|---|---|
| ID | TASK-076 |
| Parent Story | [US-029](../Story.md) Show late events and cache outages |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Revocation` |
| Specifications | SPEC-AUTH-011 |
| Depends on | Stories US-028 |

## Detailed Description

Signals for the health check.

## Technical Implementation Steps

1. Create `RevocationHealthSource.cs`.
2. Measure the time from event to use in memory in each instance.
3. Read the time of the last successful receive.
4. Report degraded when the lag is above the setting or the last refresh is older than 60 seconds, as SPEC-AUTH-011 section 11 defines.
5. Return to healthy after 5 minutes without a late event.

## Expected Output

Health source used by US-038.

## Testing Requirements

Controlled clock for lag, outage and recovery.

## Completion Criteria

All state changes are covered.
