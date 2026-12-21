# TASK-053 Add one example per type to the reference service

| Field | Value |
|---|---|
| ID | TASK-053 |
| Parent Story | [US-020](../Story.md) Use standard requirement types |
| Type | Testing |
| Projects or packages | `samples/ReferenceService`, integration tests |
| Specifications | SPEC-AUTH-007 |
| Depends on | TASK-052 |

## Detailed Description

The examples are reused in the guide.

## Technical Implementation Steps

1. Declare one permission per type.
2. Add one endpoint each.
3. Call it with a fitting and a not fitting caller.
4. Add the Rule Decision Engine SDK to the forbidden dependencies once its package ID is known.

## Expected Output

Endpoints and tests.

## Testing Requirements

Two calls per endpoint.

## Completion Criteria

All tests pass and the dependency rule is active.
