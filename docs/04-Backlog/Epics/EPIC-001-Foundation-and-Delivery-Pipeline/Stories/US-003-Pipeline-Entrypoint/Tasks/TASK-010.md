# TASK-010 Complete a validation-only run

| Field | Value |
|---|---|
| ID | TASK-010 |
| Parent Story | [US-003](../Story.md) Connect the shared pipeline template |
| Type | CI/CD |
| Projects or packages | Azure DevOps project |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-008 |

## Detailed Description

Prove the setup before feature work grows.

## Technical Implementation Steps

1. Create the pipeline and branch policy.
2. Run on `main` with publishing off.
3. Run a policy-triggered pull request build.
4. Check test results, coverage, SBOM and hashes.

## Expected Output

Links to two green runs.

## Testing Requirements

Read the evidence files of the run.

## Completion Criteria

Both runs are green (TPL-28).
