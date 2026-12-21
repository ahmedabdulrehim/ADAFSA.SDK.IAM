# TASK-054 Implement assurance and privileged requirements

| Field | Value |
|---|---|
| ID | TASK-054 |
| Parent Story | [US-021](../Story.md) Ask for stronger sign-in |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Authorization/Requirements` |
| Specifications | SPEC-AUTH-007 |
| Depends on | Stories US-013, US-020 |

## Detailed Description

Two requirement types and the settings rule.

## Technical Implementation Steps

1. Create `MinimumAssuranceRequirement.cs` and `PrivilegedRequirement.cs`.
2. Read `Auth.Assurance.MinimumByPermission` and apply the higher of code and setting (DP-10).
3. Extend `OutcomeMapper.cs` with rows 7 and 8.

## Expected Output

Both types and mapper rows.

## Testing Requirements

Every combination of level, caller type, role and setting.

## Completion Criteria

One function holds the choice of OQ-04.
