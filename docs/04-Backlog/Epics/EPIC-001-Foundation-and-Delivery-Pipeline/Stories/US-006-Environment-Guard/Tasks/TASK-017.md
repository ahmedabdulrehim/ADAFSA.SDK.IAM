# TASK-017 Implement the environment guard

| Field | Value |
|---|---|
| ID | TASK-017 |
| Parent Story | [US-006](../Story.md) Refuse test issuers in protected environments |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Configuration` |
| Specifications | SPEC-AUTH-002 |
| Depends on | Stories US-005 |

## Detailed Description

A start-up check with a short list of open environments.

## Technical Implementation Steps

1. Create `EnvironmentGuard.cs`.
2. Treat only DEV and TEST as open, compared without case.
3. Treat every other name as protected (DP-07).
4. Refuse issuers that are not marked production.
5. Refuse any content below `Auth:TestIssuer`.
6. Refuse the reserved test issuer name in `Auth:Issuers` in every environment (DP-22).

## Expected Output

Guard connected to the validator.

## Testing Requirements

Matrix test: each environment name with each issuer class and test issuer setting.

## Completion Criteria

The whole matrix passes, including unknown names.
