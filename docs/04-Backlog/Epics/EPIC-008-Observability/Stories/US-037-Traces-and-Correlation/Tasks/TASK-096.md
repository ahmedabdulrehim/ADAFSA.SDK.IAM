# TASK-096 Add the spans

| Field | Value |
|---|---|
| ID | TASK-096 |
| Parent Story | [US-037](../Story.md) Follow a request across services |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Telemetry` |
| Specifications | SPEC-AUTH-014 |
| Depends on | Stories US-036 |

## Detailed Description

Five spans as listed in SPEC-AUTH-014.

## Technical Implementation Steps

1. Start spans through the facade.
2. Add outcome and reason only.
3. Keep the parent relation to the request span.

## Expected Output

Spans for all steps.

## Testing Requirements

The collector checks names and parents for a delegated request.

## Completion Criteria

No attribute contains an identifier of a person.
