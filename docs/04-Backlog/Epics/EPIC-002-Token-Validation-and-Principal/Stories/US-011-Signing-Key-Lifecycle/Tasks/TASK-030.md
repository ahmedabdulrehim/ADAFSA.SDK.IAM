# TASK-030 Test outage and recovery

| Field | Value |
|---|---|
| ID | TASK-030 |
| Parent Story | [US-011](../Story.md) Survive key changes and issuer outages |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | TASK-029 |

## Detailed Description

Run the outage with a controlled clock.

## Technical Implementation Steps

1. Start an instance without any request and check that keys are loaded.
2. Block metadata after the first load.
3. Move the clock to 23 and to 25 hours.
4. Unblock and check recovery.
5. Repeat with one of two issuers blocked.

## Expected Output

Outage test class.

## Testing Requirements

Expect accepted, 503, accepted. The second issuer is never affected.

## Completion Criteria

All cases pass without restart.
