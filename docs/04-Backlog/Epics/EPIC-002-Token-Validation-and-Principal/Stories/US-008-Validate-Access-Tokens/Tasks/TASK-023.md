# TASK-023 Test token attacks

| Field | Value |
|---|---|
| ID | TASK-023 |
| Parent Story | [US-008](../Story.md) Validate tokens of one issuer |
| Type | Security |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.IntegrationTests` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | TASK-021 |

## Detailed Description

Negative tests from SPEC-AUTH-003 section 21.

## Technical Implementation Steps

1. Send tokens with algorithm `none`, and HS256 signed with the public key.
2. Send changed payload, wrong key, wrong audience and wrong issuer.
3. Send tokens one minute inside and outside the skew.
4. Send an empty token, a malformed token and a token longer than the server's header size limit.

## Expected Output

A negative test class.

## Testing Requirements

Each case expects 401 and no endpoint call.

## Completion Criteria

All cases pass.
