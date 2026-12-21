# TASK-067 Implement the envelope adapter

| Field | Value |
|---|---|
| ID | TASK-067 |
| Parent Story | [US-026](../Story.md) Keep the actor in message handling |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/ActorContext` |
| Specifications | SPEC-AUTH-009 |
| Depends on | Stories US-025 |

## Detailed Description

Reads the fields agreed in OQ-29.

## Technical Implementation Steps

1. Create `EnvelopeActorContext.cs`.
2. Set the context before the handler and clear it after.
3. Return none and log a warning if fields are missing.
4. Give it no link to the principal accessor.

## Expected Output

Adapter for the Messaging SDK.

## Testing Requirements

Unit tests for complete, missing and unknown fields.

## Completion Criteria

The Messaging SDK team confirms the field names.
