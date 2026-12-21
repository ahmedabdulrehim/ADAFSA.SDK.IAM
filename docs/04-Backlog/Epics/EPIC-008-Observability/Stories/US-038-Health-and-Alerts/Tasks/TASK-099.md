# TASK-099 Define the alert rules

| Field | Value |
|---|---|
| ID | TASK-099 |
| Parent Story | [US-038](../Story.md) Report health and define alerts |
| Type | Documentation |
| Projects or packages | `docs/operations.md` |
| Specifications | SPEC-AUTH-014 |
| Depends on | TASK-098 |

## Detailed Description

Rules for authentication failures, metadata refresh and resolver failures.

## Technical Implementation Steps

1. Write one query per rule with a threshold parameter.
2. Describe the first steps for the operator.
3. Warn against using this check as a liveness probe.

## Expected Output

Operations page with three rules.

## Testing Requirements

Run each query against DEV data.

## Completion Criteria

The OMH owner confirms the rules.
