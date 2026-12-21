# TASK-007 Add the reference service

| Field | Value |
|---|---|
| ID | TASK-007 |
| Parent Story | [US-002](../Story.md) Create the repository and solution |
| Type | Implementation |
| Projects or packages | `samples/ReferenceService` |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-005 |

## Detailed Description

A small service used by integration tests and the guide.

## Technical Implementation Steps

1. Add one minimal API endpoint and one controller action.
2. Add `appsettings.json` without secrets.
3. Expose `Program` to the integration tests.

## Expected Output

A running reference service without authentication yet.

## Testing Requirements

One integration test calls both endpoints.

## Completion Criteria

The test passes in the solution test run.
