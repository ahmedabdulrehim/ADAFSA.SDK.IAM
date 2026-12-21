# TASK-078 Implement the resilience pipelines

| Field | Value |
|---|---|
| ID | TASK-078 |
| Parent Story | [US-030](../Story.md) Control remote calls and caches |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Resilience` |
| Specifications | SPEC-AUTH-013 |
| Depends on | Stories US-005 |

## Detailed Description

Built from the policy named in `Auth.Resilience.Policy`.

## Technical Implementation Steps

1. Create `AuthResiliencePipelines.cs` with metadata, token endpoint and resolver pipelines.
2. Use the standard .NET resilience library.
3. Separate circuits per issuer.
4. Do not count cancelled requests as failures.
5. Stop start-up if the policy name is unknown.

## Expected Output

Three named pipelines.

## Testing Requirements

Timeout, retries, open, half-open and closed state with a controlled clock.

## Completion Criteria

One failing issuer does not open the circuit of another.
