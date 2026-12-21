# TASK-115 Support one pilot service

| Field | Value |
|---|---|
| ID | TASK-115 |
| Parent Story | [US-045](../Story.md) Publish a preview for pilot teams |
| Type | Testing |
| Projects or packages | Pilot service (external owner) |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-114 |

## Detailed Description

Early feedback on API and settings.

## Technical Implementation Steps

1. Install the packages in the pilot service in DEV.
2. Call a protected endpoint of the pilot service with and without tokens.
3. Collect problems and missing documentation.
4. Create follow-up stories.

## Expected Output

Feedback list.

## Testing Requirements

One protected endpoint works in DEV, and one workload call to a service without the SDK works.

## Completion Criteria

The pilot team confirms the list.
