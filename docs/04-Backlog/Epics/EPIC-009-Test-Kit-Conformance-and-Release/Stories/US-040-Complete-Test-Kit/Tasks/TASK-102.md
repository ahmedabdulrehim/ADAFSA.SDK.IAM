# TASK-102 Cover every refusal with the kit

| Field | Value |
|---|---|
| ID | TASK-102 |
| Parent Story | [US-040](../Story.md) Complete the test kit for service teams |
| Type | Testing |
| Projects or packages | `src/ADAFSA.Sdk.Auth.TestKit`, integration tests |
| Specifications | SPEC-AUTH-015 |
| Depends on | Stories US-024, US-028, US-039 |

## Detailed Description

One example per row of the decision table.

## Technical Implementation Steps

1. Write each example with public kit types only.
2. Add missing options to the kit.
3. Test that the guard refuses the kit's issuer in PROD.

## Expected Output

Example test class.

## Testing Requirements

The examples run in the solution test run.

## Completion Criteria

All five error codes and all rows of released features are covered. US-027 adds its own row.
