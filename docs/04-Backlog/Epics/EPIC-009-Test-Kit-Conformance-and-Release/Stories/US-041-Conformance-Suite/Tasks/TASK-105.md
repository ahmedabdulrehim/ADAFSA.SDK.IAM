# TASK-105 Add the suite to the pipeline

| Field | Value |
|---|---|
| ID | TASK-105 |
| Parent Story | [US-041](../Story.md) Prove that the identity product can change |
| Type | CI/CD |
| Projects or packages | `ADAFSA.Sdk.Auth.slnx` |
| Specifications | SPEC-AUTH-004, SPEC-AUTH-015 |
| Depends on | TASK-104 |

## Detailed Description

SRS chapter 15 requires the suite in the release pipeline.

## Technical Implementation Steps

1. Include the project in the solution test run.
2. Check that it needs no network.
3. Show its result as a separate test group.

## Expected Output

Suite in every pipeline run.

## Testing Requirements

Break one mapping on a branch and see the run fail.

## Completion Criteria

The conformance suite takes less than 5 minutes inside the test step of the pipeline.
