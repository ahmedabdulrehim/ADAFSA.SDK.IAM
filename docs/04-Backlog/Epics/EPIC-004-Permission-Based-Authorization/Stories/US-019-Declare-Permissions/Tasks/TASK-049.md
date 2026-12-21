# TASK-049 Implement the permission registry

| Field | Value |
|---|---|
| ID | TASK-049 |
| Parent Story | [US-019](../Story.md) Declare permissions and protect endpoints |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Authorization` |
| Specifications | SPEC-AUTH-007 |
| Depends on | Stories US-017 |

## Detailed Description

Holds all declarations and is read-only after start.

## Technical Implementation Steps

1. Create `PermissionRegistry.cs` and the `AddPermission` extension.
2. Refuse empty names, duplicates and permissions without requirements.
3. Check that `Auth.Assurance.MinimumByPermission` names only declared permissions.

## Expected Output

Registry with start-up rules.

## Testing Requirements

One test per rule.

## Completion Criteria

All rules of SPEC-AUTH-007 section 14 are covered.
