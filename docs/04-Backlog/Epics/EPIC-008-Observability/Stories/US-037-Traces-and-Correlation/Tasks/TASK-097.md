# TASK-097 Test the correlation ID

| Field | Value |
|---|---|
| ID | TASK-097 |
| Parent Story | [US-037](../Story.md) Follow a request across services |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-014 |
| Depends on | TASK-096 |

## Detailed Description

Compare response, log and trace.

## Technical Implementation Steps

1. Create each refusal with and without an incoming correlation ID.
2. Compare the three places.
3. Repeat across two services.

## Expected Output

Correlation tests.

## Testing Requirements

Five outcomes, two variants.

## Completion Criteria

All ten cases pass.
