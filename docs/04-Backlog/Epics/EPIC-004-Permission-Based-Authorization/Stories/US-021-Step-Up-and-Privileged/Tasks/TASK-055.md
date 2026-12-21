# TASK-055 Test the step-up response

| Field | Value |
|---|---|
| ID | TASK-055 |
| Parent Story | [US-021](../Story.md) Ask for stronger sign-in |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-007 |
| Depends on | TASK-054 |

## Detailed Description

Check the header that the BFF reads.

## Technical Implementation Steps

1. Call with a Basic user and check status, code and header.
2. Call again with a Verified token.
3. Check the administrator cases.

## Expected Output

Step-up tests.

## Testing Requirements

Parse the WWW-Authenticate header with a standard parser.

## Completion Criteria

A reviewer outside the SDK team reads the example response and confirms that a client can find the required level in it.
