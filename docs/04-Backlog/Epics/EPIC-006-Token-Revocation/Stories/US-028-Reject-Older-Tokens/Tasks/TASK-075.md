# TASK-075 Test two instances

| Field | Value |
|---|---|
| ID | TASK-075 |
| Parent Story | [US-028](../Story.md) Reject tokens issued before a revocation event |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests`, test kit |
| Specifications | SPEC-AUTH-011 |
| Depends on | TASK-074 |

## Detailed Description

Prove the limit for the SDK's share.

## Technical Implementation Steps

1. Add `FakeRevocationEvents.cs` to the test kit.
2. Start two instances with one fake cache.
3. Send one event and measure the time until both refuse.
4. Restart one instance and repeat.

## Expected Output

Test and measured time.

## Testing Requirements

Expect at most 30 seconds after the shared write.

## Completion Criteria

The result is written to `docs/revocation.md`.
