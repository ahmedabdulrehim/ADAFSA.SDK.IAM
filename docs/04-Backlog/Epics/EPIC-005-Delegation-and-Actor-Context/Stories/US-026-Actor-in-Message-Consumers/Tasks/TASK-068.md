# TASK-068 Test a message round trip

| Field | Value |
|---|---|
| ID | TASK-068 |
| Parent Story | [US-026](../Story.md) Keep the actor in message handling |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-009 |
| Depends on | TASK-067 |

## Detailed Description

Request, message, consumer and second message.

## Technical Implementation Steps

1. Send messages from 20 parallel requests.
2. Compare actor in each consumer.
3. Send a second message from the consumer.
4. Search all messages for the test tokens.

## Expected Output

Round trip test.

## Testing Requirements

Run with parallel consumers.

## Completion Criteria

No mixed actors and no token found.
