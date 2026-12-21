# TASK-056 Implement the handler interface

| Field | Value |
|---|---|
| ID | TASK-056 |
| Parent Story | [US-022](../Story.md) Check access to a single resource |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Authorization` |
| Specifications | SPEC-AUTH-007 |
| Depends on | Stories US-019 |

## Detailed Description

A generic interface and a small service that calls it.

## Technical Implementation Steps

1. Create `IResourceAuthorizationHandler.cs`.
2. Create `ResourceAuthorizer.cs` that finds the handler and turns the result into an outcome.
3. Refuse on exception or missing handler.

## Expected Output

Interface, service and API snapshot.

## Testing Requirements

Unit tests for allowed, refused, exception and missing handler.

## Completion Criteria

All four cases are covered.
