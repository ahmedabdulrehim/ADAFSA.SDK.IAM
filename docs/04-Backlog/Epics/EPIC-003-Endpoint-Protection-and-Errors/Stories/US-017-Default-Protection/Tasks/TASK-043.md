# TASK-043 Implement the fallback policy

| Field | Value |
|---|---|
| ID | TASK-043 |
| Parent Story | [US-017](../Story.md) Protect every endpoint by default |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-006, SPEC-AUTH-008 |
| Depends on | Stories US-015, US-016 |

## Detailed Description

Default rule for all endpoints without a marker.

## Technical Implementation Steps

1. Create `FallbackPolicy.cs` that requires a User principal.
2. Set it as default and fallback policy.
3. Give no option to switch it off.

## Expected Output

Policy active in the reference service.

## Testing Requirements

Integration tests for User, Service, channel client and no token.

## Completion Criteria

The "Unmarked" row of the caller table passes.
