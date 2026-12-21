# TASK-052 Implement the requirement types

| Field | Value |
|---|---|
| ID | TASK-052 |
| Parent Story | [US-020](../Story.md) Use standard requirement types |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Authorization/Requirements` |
| Specifications | SPEC-AUTH-007 |
| Depends on | Stories US-019 |

## Detailed Description

One class per type, without network calls.

## Technical Implementation Steps

1. Create `ScopeRequirement.cs`, `RoleRequirement.cs`, `ApplicationRoleRequirement.cs` and `PrincipalTypeRequirement.cs`.
2. Accept when one of several values matches.
3. Create `DelegationRequirement.cs` that always refuses until US-023 supplies the check.

## Expected Output

Five requirement types.

## Testing Requirements

Tests for met, not met and missing data per type.

## Completion Criteria

Each type can be used in `AddPermission`.
