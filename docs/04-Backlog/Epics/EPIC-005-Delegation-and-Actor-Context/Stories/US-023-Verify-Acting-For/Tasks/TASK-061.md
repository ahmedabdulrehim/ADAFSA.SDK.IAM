# TASK-061 Add a fake resolver to the test kit

| Field | Value |
|---|---|
| ID | TASK-061 |
| Parent Story | [US-023](../Story.md) Verify who the user acts for |
| Type | Testing |
| Projects or packages | `src/ADAFSA.Sdk.Auth.TestKit` |
| Specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-013 |
| Depends on | TASK-058 |

## Detailed Description

Service teams need it for their own tests.

## Technical Implementation Steps

1. Create `FakeDelegationResolver.cs`.
2. Support grants per user, party and permission, plus refusal, delay and failure.
3. Count the calls.

## Expected Output

Public fake in the test kit.

## Testing Requirements

Use it in the integration tests of this story.

## Completion Criteria

No integration test needs the real service.
