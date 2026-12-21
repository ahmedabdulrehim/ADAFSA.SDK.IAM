# TASK-119 Test that bodies reveal nothing

| Field | Value |
|---|---|
| ID | TASK-119 |
| Parent Story | [US-047](../Story.md) Use the common error envelope |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-005 |
| Depends on | TASK-118 |

## Detailed Description

Compare and search refusal bodies.

## Technical Implementation Steps

1. Produce a 401 for each reason category and compare the bodies.
2. Search all bodies for permission names, role names and parts of tokens.
3. Force an exception in the handler and check that access is refused.

## Expected Output

Leak tests.

## Testing Requirements

Minimal API and controller.

## Completion Criteria

All comparisons pass.
