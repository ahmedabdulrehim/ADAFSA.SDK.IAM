# TASK-024 Implement the scheme selector

| Field | Value |
|---|---|
| ID | TASK-024 |
| Parent Story | [US-009](../Story.md) Trust several issuers at once |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authentication` |
| Specifications | SPEC-AUTH-003 |
| Depends on | Stories US-008 |

## Detailed Description

Pick the scheme before validation.

## Technical Implementation Steps

1. Create `IssuerSchemeSelector.cs`.
2. Read the issuer with the Microsoft token handler only.
3. Return a scheme that always fails if there is no match.
4. Register one scheme per entry of `Auth.Issuers[]`.

## Expected Output

Selector and registration loop.

## Testing Requirements

Unit tests for known, unknown, missing and unreadable issuer.

## Completion Criteria

No metadata call happens for an unknown issuer.
