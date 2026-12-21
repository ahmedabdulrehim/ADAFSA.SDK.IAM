# TASK-089 Inspect the shared cache

| Field | Value |
|---|---|
| ID | TASK-089 |
| Parent Story | [US-034](../Story.md) Prove safe caching and concurrency |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-013 |
| Depends on | Stories US-024, US-028, US-033 |

## Detailed Description

Search everything that was written during the test run.

## Technical Implementation Steps

1. Record all writes in the fake cache.
2. Search for every token and key that the test kit created.
3. Check the key format of each entry type.

## Expected Output

Cache inspection test.

## Testing Requirements

A planted token must be found, to prove the search works.

## Completion Criteria

Only the four allowed entry types exist.
