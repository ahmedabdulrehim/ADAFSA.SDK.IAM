# TASK-106 Write the measurement

| Field | Value |
|---|---|
| ID | TASK-106 |
| Parent Story | [US-042](../Story.md) Prove the latency target |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.PerformanceTests` |
| Specifications | SPEC-AUTH-003 |
| Depends on | Stories US-028, US-036 |

## Detailed Description

Repeatable measurement with a fixed method.

## Technical Implementation Steps

1. Build the project as a console application, not a test project (DP-26).
2. Measure validation, revocation check and mapping without network.
3. Warm up before measuring.
4. Report 50th, 95th and 99th percentile.
5. Write hardware and load into the report.

## Expected Output

Measurement project and report.

## Testing Requirements

Three runs differ by less than 10 percent.

## Completion Criteria

The method is agreed in OQ-32.
