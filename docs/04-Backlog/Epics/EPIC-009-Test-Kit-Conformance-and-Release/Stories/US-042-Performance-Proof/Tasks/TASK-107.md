# TASK-107 Run it for the release

| Field | Value |
|---|---|
| ID | TASK-107 |
| Parent Story | [US-042](../Story.md) Prove the latency target |
| Type | Testing |
| Projects or packages | Agreed test environment |
| Specifications | SPEC-AUTH-003 |
| Depends on | TASK-106 |

## Detailed Description

Evidence for NFR-001.

## Technical Implementation Steps

1. Run on the agreed hardware.
2. Compare with the target.
3. If the target is missed, find the slowest step and create a follow-up story.

## Expected Output

Report in `docs/evidence/`.

## Testing Requirements

Manual run per release candidate.

## Completion Criteria

The architect accepts the report.
