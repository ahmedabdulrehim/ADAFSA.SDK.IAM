# TASK-009 Propose the validator change to the template owners

| Field | Value |
|---|---|
| ID | TASK-009 |
| Parent Story | [US-003](../Story.md) Connect the shared pipeline template |
| Type | CI/CD |
| Projects or packages | Template repository (external owner) |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-008 |

## Detailed Description

`tests/Validate-Pipelines.ps1` must accept a seventh SDK, `Auth`, with three packages, higher versions and a release tag (TCN-07, TCN-15).

## Technical Implementation Steps

1. Prepare a pull request that adds the SDK to the list at line 288 and to the counts at lines 331 to 333.
2. Propose to replace the fixed `0.1` (line 322) with a version pattern.
3. Propose to accept a protected tag in line 311.
4. Ask the template owners to review.

## Expected Output

A pull request owned by the template team.

## Testing Requirements

Run the script with `-SdkRoot` against all SDK repositories.

## Completion Criteria

The change is merged, or the owners' refusal is recorded as a risk.
