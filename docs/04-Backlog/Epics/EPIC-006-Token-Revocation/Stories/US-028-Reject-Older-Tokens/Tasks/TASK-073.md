# TASK-073 Implement store and background refresh

| Field | Value |
|---|---|
| ID | TASK-073 |
| Parent Story | [US-028](../Story.md) Reject tokens issued before a revocation event |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Revocation` |
| Specifications | SPEC-AUTH-011 |
| Depends on | TASK-072 |

## Detailed Description

Shared cache with a local copy of the recent set (DP-09).

## Technical Implementation Steps

1. Create `RevocationStore.cs` with the layout chosen after OQ-16, keeping the invariants of SPEC-AUTH-011 section 11.
2. Load the set before the service reports ready, with the retry count of the Caching pipeline (DP-30).
3. Use the latest time per subject.
4. Refresh it every 30 seconds in a background service.
5. Keep entries for 60 minutes plus clock skew.

## Expected Output

Store with a memory-only read.

## Testing Requirements

Controlled clock: refresh, retention and start with existing entries. Two consumers write two events in the same minute; both are read.

## Completion Criteria

The read method makes no remote call.
