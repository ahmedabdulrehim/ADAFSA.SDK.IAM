# TASK-038 Implement the accessor

| Field | Value |
|---|---|
| ID | TASK-038 |
| Parent Story | [US-015](../Story.md) Read the principal anywhere in the request |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Principal`, AspNetCore package |
| Specifications | SPEC-AUTH-004 |
| Depends on | Stories US-012 |

## Detailed Description

A read-only public interface with an internal setter.

## Technical Implementation Steps

1. Create `IUdpPrincipalAccessor.cs` and an implementation based on `AsyncLocal`.
2. Set it in the SDK middleware after authentication, before the next step runs (DP-29).
3. Return none outside a context.
4. Keep the raw token in a separate internal holder that is cleared at request end (DP-18).

## Expected Output

Accessor and token holder.

## Testing Requirements

Unit tests for nested and parallel contexts.

## Completion Criteria

The raw token is not reachable from public types.
