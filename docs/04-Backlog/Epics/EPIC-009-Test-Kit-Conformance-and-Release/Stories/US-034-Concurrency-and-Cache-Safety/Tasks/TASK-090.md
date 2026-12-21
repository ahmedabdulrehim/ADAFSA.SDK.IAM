# TASK-090 Run the mixed load test

| Field | Value |
|---|---|
| ID | TASK-090 |
| Parent Story | [US-034](../Story.md) Prove safe caching and concurrency |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.PerformanceTests` |
| Specifications | SPEC-AUTH-013 |
| Depends on | Stories US-024, US-028, US-033 |

## Detailed Description

Parallel requests with all features on.

## Technical Implementation Steps

1. Run the console application of DP-26 outside the template test run.
2. Send requests of 200 users with delegation, outbound calls and revocation events.
3. Compare identity in each response.
4. Watch the thread pool queue.
5. Slow down one dependency during the run.

## Expected Output

Load test and report.

## Testing Requirements

Run for 10 minutes before a release.

## Completion Criteria

No mixed identity and no growing thread pool queue.
