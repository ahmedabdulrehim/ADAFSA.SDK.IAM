# TASK-031 Create the principal model

| Field | Value |
|---|---|
| ID | TASK-031 |
| Parent Story | [US-012](../Story.md) Map claims to one principal |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Principal` |
| Specifications | SPEC-AUTH-004 |
| Depends on | Stories US-010 |

## Detailed Description

Immutable public types.

## Technical Implementation Steps

1. Create `UdpPrincipal.cs`, `PrincipalType.cs`, `IdentityPool.cs` and `AssuranceLevel.cs`.
2. Add the fields of SPEC-AUTH-004 section 11.
3. Add no business-tenant field, raw token or claim list.
4. Build SubjectId from issuer and subject.

## Expected Output

Public types and updated API snapshot.

## Testing Requirements

Equality test: same `oid` from two issuers differs.

## Completion Criteria

The API review confirms the field list.
