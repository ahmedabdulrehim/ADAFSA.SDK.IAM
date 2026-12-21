# TASK-057 Add an ownership example

| Field | Value |
|---|---|
| ID | TASK-057 |
| Parent Story | [US-022](../Story.md) Check access to a single resource |
| Type | Documentation |
| Projects or packages | `samples/ReferenceService`, `docs/authorization.md` |
| Specifications | SPEC-AUTH-007 |
| Depends on | TASK-056 |

## Detailed Description

Show the pattern with a record that belongs to a user.

## Technical Implementation Steps

1. Add an endpoint that loads a record and asks the authorizer.
2. Write the handler.
3. Describe when to use a permission and when a resource check.

## Expected Output

Example and documentation page.

## Testing Requirements

Integration test with own and foreign record.

## Completion Criteria

Own record gives 200 and foreign record gives 403.
