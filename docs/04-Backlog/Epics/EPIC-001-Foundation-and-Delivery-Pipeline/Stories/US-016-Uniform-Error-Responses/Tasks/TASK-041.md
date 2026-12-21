# TASK-041 Implement outcome model and writer

| Field | Value |
|---|---|
| ID | TASK-041 |
| Parent Story | [US-016](../Story.md) Answer refusals from one place |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Errors`, AspNetCore package |
| Specifications | SPEC-AUTH-005 |
| Depends on | Stories US-007, US-035 |

## Detailed Description

The only place that writes a refusal.

## Technical Implementation Steps

1. Create `AuthOutcome.cs` with the five outcomes.
2. Create `AuthResponseWriter.cs` with the table of SPEC-AUTH-005 section 11.
3. Create `IErrorEnvelopeFormatter.cs` as an internal interface with a minimal formatter.
4. Use the trace ID of the current request activity as correlation ID (interim rule of OQ-03).
5. Connect the writer to the challenge and forbid events and to the authorization result handler.
6. Call the telemetry facade once per refusal.

## Expected Output

Writer used by all refusals.

## Testing Requirements

Unit test per outcome for status, code, header and body.

## Completion Criteria

No other class in `src/` sets 401, 403 or 503.
