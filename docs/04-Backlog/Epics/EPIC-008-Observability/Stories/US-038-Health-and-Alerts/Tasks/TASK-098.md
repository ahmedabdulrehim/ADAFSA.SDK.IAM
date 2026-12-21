# TASK-098 Implement the health check

| Field | Value |
|---|---|
| ID | TASK-098 |
| Parent Story | [US-038](../Story.md) Report health and define alerts |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Health` |
| Specifications | SPEC-AUTH-014 |
| Depends on | Stories US-011, US-029, US-036 |

## Detailed Description

Standard .NET health check.

## Technical Implementation Steps

1. Create `AuthHealthCheck.cs`.
2. Combine `IssuerKeyState` and `RevocationHealthSource`.
3. Return the worst state with issuer names.
4. Use "keys not loaded" and "revocation set not loaded" only for a startup probe; running instances stay ready (OQ-23).
5. Make no remote call in the check.

## Expected Output

Health check registered by `AddUdpAuth`.

## Testing Requirements

One test per row of the health table.

## Completion Criteria

Two issuers, one without keys, gives degraded. Both without keys gives unhealthy.
