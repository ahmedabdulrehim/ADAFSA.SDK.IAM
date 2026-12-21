# TASK-021 Configure the bearer scheme

| Field | Value |
|---|---|
| ID | TASK-021 |
| Parent Story | [US-008](../Story.md) Validate tokens of one issuer |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authentication` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | Stories US-007, US-016, US-039 |

## Detailed Description

One scheme built from an issuer setting.

## Technical Implementation Steps

1. Create `IssuerSchemeConfigurator.cs`.
2. Set metadata address, audiences, clock skew and allowed algorithms.
3. Require signed tokens and expiry.
4. Switch off the automatic renaming of claims.
5. Return 401 when the header is missing, malformed or repeated.

## Expected Output

Scheme configuration registered by `AddUdpAuth`, with a green integration test for one issuer. The spike for the hook points of DP-29 is written down.

## Testing Requirements

Integration test with a valid token from the test kit.

## Completion Criteria

A valid token passes and a missing token gets 401.
