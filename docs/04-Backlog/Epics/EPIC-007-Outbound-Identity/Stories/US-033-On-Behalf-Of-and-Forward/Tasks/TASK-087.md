# TASK-087 Implement on-behalf-of and forward

| Field | Value |
|---|---|
| ID | TASK-087 |
| Parent Story | [US-033](../Story.md) Call other services for the user |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Outbound` |
| Specifications | SPEC-AUTH-012 |
| Depends on | TASK-086 |

## Detailed Description

Two more modes in the token handler.

## Technical Implementation Steps

1. Extend `TokenAcquirer.cs` with the exchange in the issuing tenant.
2. At start-up, check that the AKS client ID is the application behind the audience of each issuer used for on-behalf-of (client ID or `api://<client ID>`), and log the result.
3. Limit the user token cache to 10,000 entries (DP-25).
4. Read the user token from the request holder only.
5. Throw the typed exception if the token is gone, and never use the workload token instead.

## Expected Output

Both modes.

## Testing Requirements

Two services in a chain; two users in parallel; token gone; exchange refused; warning for a delegated request.

## Completion Criteria

No test falls back to the workload identity.
