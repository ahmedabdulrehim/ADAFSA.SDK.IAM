# TASK-020 Connect the reference service and a worker test

| Field | Value |
|---|---|
| ID | TASK-020 |
| Parent Story | [US-007](../Story.md) Register the SDK with two calls |
| Type | Testing |
| Projects or packages | `samples/ReferenceService`, integration tests |
| Specifications | SPEC-AUTH-002 |
| Depends on | TASK-019 |

## Detailed Description

Show both hosts in the test run.

## Technical Implementation Steps

1. Add both calls to the reference service.
2. Create a generic host in the tests that uses `AddUdpAuthCore`.
3. Check the resolved services.

## Expected Output

Two host tests.

## Testing Requirements

Run in the normal solution test run.

## Completion Criteria

Both tests pass.
