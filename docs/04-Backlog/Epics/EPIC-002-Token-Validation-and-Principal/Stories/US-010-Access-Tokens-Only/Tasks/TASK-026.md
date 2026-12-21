# TASK-026 Implement the token type check

| Field | Value |
|---|---|
| ID | TASK-026 |
| Parent Story | [US-010](../Story.md) Accept only access tokens |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Validation` |
| Specifications | SPEC-AUTH-003 |
| Depends on | Stories US-009 |

## Detailed Description

A check that runs after the signature check.

## Technical Implementation Steps

1. Create `AccessTokenCheck.cs`.
2. Accept only if a delegated scope is present, or the profile's positive application marker (Entra: `idtyp` = `app`).
3. Refuse a token that carries an ID-token claim such as `nonce`, even with roles.
4. Otherwise fail with reason `token_type`.
5. Read claim names from the mapping profile.

## Expected Output

Check connected to all schemes.

## Testing Requirements

Unit tests for each marker and for none.

## Completion Criteria

An ID token with the right audience is refused.
