# TASK-058 Implement header parser and resolver interface

| Field | Value |
|---|---|
| ID | TASK-058 |
| Parent Story | [US-023](../Story.md) Verify who the user acts for |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Delegation` |
| Specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-013 |
| Depends on | Stories US-020, US-030, US-032 |

## Detailed Description

The stable part that does not depend on the remote contract.

## Technical Implementation Steps

1. Create `ActingForParser.cs` with the format from OQ-10.
2. Create `IDelegationResolver.cs`, the query type and the grant type of SPEC-AUTH-008 section 11.
3. Refuse repeated, empty and unknown values.
4. Refuse contexts that cannot be checked (DP-12).

## Expected Output

Parser, interface and types.

## Testing Requirements

Unit tests for each refusal case.

## Completion Criteria

The API review approves the interface.
