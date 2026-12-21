# TASK-004 Measure token times in both tenants

| Field | Value |
|---|---|
| ID | TASK-004 |
| Parent Story | [US-001](../Story.md) Close blocking decisions and get access |
| Type | Security |
| Projects or packages | Test tenants |
| Specifications | SPEC-AUTH-001, SPEC-AUTH-002 |
| Depends on | TASK-003 |

## Detailed Description

The revocation rule depends on how the tenants set issue time and lifetime (OQ-14, OQ-15).

## Technical Implementation Steps

1. Request staff, customer and application tokens.
2. Compare `iat`, `nbf` and `exp` with the real time of issue.
3. Repeat after a role change.
4. Record the result with OQ-14 and OQ-15.

## Expected Output

Table of measured times.

## Testing Requirements

At least ten tokens per kind.

## Completion Criteria

The measurement table is attached to OQ-14 and OQ-15.
