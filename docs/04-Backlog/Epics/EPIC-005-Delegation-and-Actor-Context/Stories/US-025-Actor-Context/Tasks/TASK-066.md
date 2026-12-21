# TASK-066 Provide the actor context interface

| Field | Value |
|---|---|
| ID | TASK-066 |
| Parent Story | [US-025](../Story.md) Show who acted and for whom |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/ActorContext` |
| Specifications | SPEC-AUTH-009 |
| Depends on | TASK-065 |

## Detailed Description

Public interface read by other SDKs.

## Technical Implementation Steps

1. Create `IActorContextProvider.cs`.
2. Return actor, type, display name and represented party.
3. Add Actor and OnBehalfOf to the log context.

## Expected Output

Interface, implementation and API snapshot.

## Testing Requirements

A fake Audit Trail SDK reads it in an integration test.

## Completion Criteria

The Audit Trail SDK team confirms the fields.
