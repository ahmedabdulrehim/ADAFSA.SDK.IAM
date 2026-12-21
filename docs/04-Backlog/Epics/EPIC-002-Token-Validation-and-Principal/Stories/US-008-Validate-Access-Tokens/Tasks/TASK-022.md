# TASK-022 Classify validation failures

| Field | Value |
|---|---|
| ID | TASK-022 |
| Parent Story | [US-008](../Story.md) Validate tokens of one issuer |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Validation` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | TASK-021 |

## Detailed Description

Turn library exceptions into the reason categories of SPEC-AUTH-003 section 11.

## Technical Implementation Steps

1. Create `ValidationFailureClassifier.cs`.
2. Map each Microsoft exception type to one category.
3. Use the category `other` for exception types without a category.
4. Never copy exception text.

## Expected Output

Classifier with a closed list of reasons.

## Testing Requirements

One unit test per category and one for an unknown exception.

## Completion Criteria

Every category is reachable in a test.
