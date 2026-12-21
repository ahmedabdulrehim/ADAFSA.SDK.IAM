# TASK-047 Implement marker and policy

| Field | Value |
|---|---|
| ID | TASK-047 |
| Parent Story | [US-018](../Story.md) Allow controlled public reading |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-006 |
| Depends on | Stories US-014, US-017 |

## Detailed Description

Public marker for actions and minimal APIs.

## Technical Implementation Steps

1. Create `PublicReadAttribute.cs` and the `.PublicRead()` extension, with the interim declaration form of SPEC-AUTH-006 section 10 (OQ-06).
2. Create a policy that accepts only a channel client without an end-user.
3. Refuse a user token (interim rule of OQ-07).

## Expected Output

Marker, policy and updated API snapshot.

## Testing Requirements

The "PublicRead" row of the caller table.

## Completion Criteria

The row passes for both endpoint styles.
