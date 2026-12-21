# TASK-015 Create the settings validator

| Field | Value |
|---|---|
| ID | TASK-015 |
| Parent Story | [US-005](../Story.md) Read and check the Auth settings |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Configuration` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-003 |
| Depends on | TASK-014 |

## Detailed Description

Check the rules of SPEC-AUTH-002 section 14 that do not need the environment.

## Technical Implementation Steps

1. Create `AuthOptionsValidator.cs` with one method per rule.
2. Collect all errors before failing.
3. Run it at host start, before traffic.
4. Give other features a way to add rules.

## Expected Output

Validator and exception text with setting names only.

## Testing Requirements

Table-driven test with one passing and one failing case per rule.

## Completion Criteria

No message contains a setting value.
