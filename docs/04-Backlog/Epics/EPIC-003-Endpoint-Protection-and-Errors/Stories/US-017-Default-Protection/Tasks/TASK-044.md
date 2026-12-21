# TASK-044 Implement the endpoint inspector

| Field | Value |
|---|---|
| ID | TASK-044 |
| Parent Story | [US-017](../Story.md) Protect every endpoint by default |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-006, SPEC-AUTH-008 |
| Depends on | TASK-043 |

## Detailed Description

Check all endpoints once at start-up.

## Technical Implementation Steps

1. Create `EndpointInspector.cs` that reads the endpoint data sources after mapping.
2. Stop on an anonymous marker outside health endpoints. A health endpoint is one mapped with the .NET health check mapping, on any port; log a warning when it is not on a management port.
3. Stop on any authorization metadata that is not an SDK marker, except on health endpoints.
4. Offer an internal rule interface `IEndpointRule` that later stories implement.

## Expected Output

Inspector with the first rule.

## Testing Requirements

Unit tests with sample endpoint lists.

## Completion Criteria

The error message names method and route.
