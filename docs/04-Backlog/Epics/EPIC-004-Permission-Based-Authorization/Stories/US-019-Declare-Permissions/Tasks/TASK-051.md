# TASK-051 Test the decision order

| Field | Value |
|---|---|
| ID | TASK-051 |
| Parent Story | [US-019](../Story.md) Declare permissions and protect endpoints |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.UnitTests` |
| Specifications | SPEC-AUTH-007 |
| Depends on | TASK-050 |

## Detailed Description

Protect the table against later changes.

## Technical Implementation Steps

1. Write one test per row.
2. Write one test per pair of neighbouring rows that both fail.
3. Check the outcome of the earlier row.

## Expected Output

Decision table tests.

## Testing Requirements

Table-driven unit test.

## Completion Criteria

Every row available in this phase is covered. Later stories add their rows.
