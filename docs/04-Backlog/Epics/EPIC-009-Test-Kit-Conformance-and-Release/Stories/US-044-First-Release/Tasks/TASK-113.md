# TASK-113 Decide and add package signing

| Field | Value |
|---|---|
| ID | TASK-113 |
| Parent Story | [US-044](../Story.md) Release the first complete version |
| Type | Security |
| Projects or packages | Template repository (external owner) |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-110 |

## Detailed Description

SRS chapter 15 requires signing. The template has no signing step (TCN-11).

## Technical Implementation Steps

1. Track the decision on OQ-22 with the template owners, who own any signing step.
2. If a signing step is added, check that it regenerates `package-hashes.json`, which the template compares before publishing.
3. Verify the signature after installation.
4. Until then, block production use in the release notes.

## Expected Output

Signing step, or an accepted deviation.

## Testing Requirements

Verify the signature of an installed package.

## Completion Criteria

Packages are signed, or the deviation is accepted in writing.
