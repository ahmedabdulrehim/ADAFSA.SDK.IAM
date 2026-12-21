# TASK-050 Implement markers and evaluation

| Field | Value |
|---|---|
| ID | TASK-050 |
| Parent Story | [US-019](../Story.md) Declare permissions and protect endpoints |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-007 |
| Depends on | TASK-049 |

## Detailed Description

Connect permissions to ASP.NET Core authorization.

## Technical Implementation Steps

1. Create `RequirePermissionAttribute.cs` and the `.RequirePermission()` extension.
2. Create `PermissionPolicyProvider.cs` and `PermissionEvaluator.cs`.
3. Evaluate steps 5 to 9 in order in one SDK handler that stops at the first failure (DP-24).
4. Create `OutcomeMapper.cs` as the only place that maps a failed requirement to an outcome.
5. Treat exceptions as not met, except dependency failures at step 9, which give 503 (SPEC-AUTH-007 section 12).

## Expected Output

Working permission check.

## Testing Requirements

Integration tests for both endpoint styles.

## Completion Criteria

The inspector stops on undeclared names and on two markers.
