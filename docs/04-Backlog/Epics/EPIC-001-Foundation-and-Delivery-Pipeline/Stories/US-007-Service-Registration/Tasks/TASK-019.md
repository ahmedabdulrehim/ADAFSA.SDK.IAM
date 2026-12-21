# TASK-019 Create the registration methods

| Field | Value |
|---|---|
| ID | TASK-019 |
| Parent Story | [US-007](../Story.md) Register the SDK with two calls |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth`, `src/ADAFSA.Sdk.Auth.AspNetCore` |
| Specifications | SPEC-AUTH-002 |
| Depends on | Stories US-005 |

## Detailed Description

Public entry points of the SDK.

## Technical Implementation Steps

1. Create `AuthCoreServiceCollectionExtensions.cs` with `AddUdpAuthCore`.
2. Create `AuthServiceCollectionExtensions.cs` with `AddUdpAuth`, which calls the core method.
3. Create `AuthApplicationBuilderExtensions.cs` with `UseUdpAuth`, which adds authentication and then authorization.
4. Make repeated calls safe.

## Expected Output

Three public methods and updated API snapshots.

## Testing Requirements

Unit tests for repeated calls and for the missing call.

## Completion Criteria

The web and worker hosts start.
