# TASK-118 Implement the error envelope

| Field | Value |
|---|---|
| ID | TASK-118 |
| Parent Story | [US-047](../Story.md) Use the common error envelope |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Errors` |
| Specifications | SPEC-AUTH-005 |
| Depends on | Stories US-011, US-016, US-017 |

## Detailed Description

A formatter that follows the Common SRS schema.

## Technical Implementation Steps

1. Create `CommonErrorEnvelopeFormatter.cs` with the schema from the answer to OQ-03.
2. Take the correlation ID from the platform's source.
3. Remove the minimal formatter.

## Expected Output

Envelope formatter.

## Testing Requirements

Validate the body against the schema.

## Completion Criteria

The owner of the Common SRS confirms an example of each code.
