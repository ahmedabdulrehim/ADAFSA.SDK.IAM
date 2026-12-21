# TASK-039 Test separation under load

| Field | Value |
|---|---|
| ID | TASK-039 |
| Parent Story | [US-015](../Story.md) Read the principal anywhere in the request |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-004 |
| Depends on | TASK-038 |

## Detailed Description

Find leaks between requests.

## Technical Implementation Steps

1. Send 1,000 parallel requests with 50 users.
2. Compare the principal with the token in each response.
3. Start a background task in each request and compare again.

## Expected Output

Separation test.

## Testing Requirements

Run it ten times in a row.

## Completion Criteria

No mismatch in any run.
