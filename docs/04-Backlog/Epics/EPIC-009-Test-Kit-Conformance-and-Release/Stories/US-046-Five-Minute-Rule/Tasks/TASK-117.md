# TASK-117 Run and record the test

| Field | Value |
|---|---|
| ID | TASK-117 |
| Parent Story | [US-046](../Story.md) Prove the five-minute rule end to end |
| Type | Security |
| Projects or packages | TEST environment |
| Specifications | SPEC-AUTH-011 |
| Depends on | TASK-116 |

## Detailed Description

Measure each way of changing a role.

## Technical Implementation Steps

1. Remove a role through the Integration API, the governance tool and the tenant.
2. Block an account.
3. Measure the time until both services refuse.
4. Repeat ten times.

## Expected Output

Record in `docs/evidence/`.

## Testing Requirements

The longest time counts.

## Completion Criteria

The longest time is under 5 minutes, or the gap has an owner.
