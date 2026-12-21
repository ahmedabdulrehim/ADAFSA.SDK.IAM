# TASK-104 Build the scenario suite

| Field | Value |
|---|---|
| ID | TASK-104 |
| Parent Story | [US-041](../Story.md) Prove that the identity product can change |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.ConformanceTests` |
| Specifications | SPEC-AUTH-004, SPEC-AUTH-015 |
| Depends on | Stories US-033, US-040 |

## Detailed Description

Scenarios that do not know the issuer.

## Technical Implementation Steps

1. Write scenarios for valid and invalid tokens, all caller types, levels, permissions and workload tokens.
2. Take issuer and profile from a settings file.
3. Create settings for the Entra-like and the second issuer.

## Expected Output

Suite with two settings files.

## Testing Requirements

Run each scenario for both issuers.

## Completion Criteria

No scenario contains a claim name.
