# TASK-040 Take a first latency measurement

| Field | Value |
|---|---|
| ID | TASK-040 |
| Parent Story | [US-015](../Story.md) Read the principal anywhere in the request |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.PerformanceTests` |
| Specifications | SPEC-AUTH-004 |
| Depends on | TASK-038 |

## Detailed Description

An early warning for the 2 ms target. The proof follows in US-042.

## Technical Implementation Steps

1. Measure validation and mapping with loaded keys.
2. Report the 95th percentile and the slowest step.
3. Record the machine.

## Expected Output

First report.

## Testing Requirements

Three runs.

## Completion Criteria

The result is known before authorization is built.
