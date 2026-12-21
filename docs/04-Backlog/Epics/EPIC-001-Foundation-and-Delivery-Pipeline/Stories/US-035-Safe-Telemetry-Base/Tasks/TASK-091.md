# TASK-091 Implement the telemetry facade

| Field | Value |
|---|---|
| ID | TASK-091 |
| Parent Story | [US-035](../Story.md) Create safe telemetry from the start |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Telemetry` |
| Specifications | SPEC-AUTH-014 |
| Depends on | Stories US-002 |

## Detailed Description

The only place that writes telemetry.

## Technical Implementation Steps

1. Create `AuthTelemetry.cs` with one method per event of SPEC-AUTH-014.
2. Define names as constants.
3. Accept only identifiers, enumerations and configured names.
4. Catch errors of the telemetry system.

## Expected Output

Facade with log methods, meter and activity source.

## Testing Requirements

A failing logger does not change the caller's result.

## Completion Criteria

Names match SPEC-AUTH-014.
