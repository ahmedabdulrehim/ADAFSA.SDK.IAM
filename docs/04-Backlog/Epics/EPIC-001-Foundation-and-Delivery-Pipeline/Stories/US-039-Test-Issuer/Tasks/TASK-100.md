# TASK-100 Implement the test issuer

| Field | Value |
|---|---|
| ID | TASK-100 |
| Parent Story | [US-039](../Story.md) Create test tokens without a real tenant |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.TestKit` |
| Specifications | SPEC-AUTH-015 |
| Depends on | Stories US-002 |

## Detailed Description

OpenID Connect metadata and keys inside the process.

## Technical Implementation Steps

1. Create `UdpAuthTestKit.cs` as entry point and `TestIssuer.cs`.
2. Serve metadata and keys through an in-process HTTP handler with an HTTPS address.
3. Create keys at run time.
4. Support key rollover and outage.
5. Count metadata calls.

## Expected Output

Test issuer.

## Testing Requirements

The Microsoft metadata client can read it.

## Completion Criteria

No key is stored in the repository.
