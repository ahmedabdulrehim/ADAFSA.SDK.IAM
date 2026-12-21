# TASK-095 Check the metrics in Azure Monitor

| Field | Value |
|---|---|
| ID | TASK-095 |
| Parent Story | [US-036](../Story.md) Log refusals and count outcomes |
| Type | Testing |
| Projects or packages | DEV environment |
| Specifications | SPEC-AUTH-014 |
| Depends on | TASK-093 |

## Detailed Description

The path through the APM SDK cannot be tested in process.

## Technical Implementation Steps

1. Run the reference service in DEV.
2. Create each outcome once.
3. Search the metrics in Azure Monitor.
4. Save the queries.

## Expected Output

Test record and queries in `docs/evidence/`.

## Testing Requirements

Manual run.

## Completion Criteria

All eight metrics are visible.
