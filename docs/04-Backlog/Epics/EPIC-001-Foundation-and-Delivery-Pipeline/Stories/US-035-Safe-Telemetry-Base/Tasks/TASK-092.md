# TASK-092 Scan for direct telemetry use

| Field | Value |
|---|---|
| ID | TASK-092 |
| Parent Story | [US-035](../Story.md) Create safe telemetry from the start |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.UnitTests` |
| Specifications | SPEC-AUTH-014 |
| Depends on | TASK-091 |

## Detailed Description

Keep the facade the only way.

## Technical Implementation Steps

1. Add a source test for the three types outside `Telemetry/`.
2. Create a test collector that captures logs, metrics and spans for later stories.

## Expected Output

Scan test and collector.

## Testing Requirements

A sample violation fails the scan.

## Completion Criteria

The test runs in the solution test run.
