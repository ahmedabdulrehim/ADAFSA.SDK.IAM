# TASK-065 Build the actor fields

| Field | Value |
|---|---|
| ID | TASK-065 |
| Parent Story | [US-025](../Story.md) Show who acted and for whom |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/ActorContext` |
| Specifications | SPEC-AUTH-009 |
| Depends on | Stories US-023 |

## Detailed Description

Add the fields to the principal after delegation is verified.

## Technical Implementation Steps

1. Create `ActorBuilder.cs`.
2. Apply the actor type table of SPEC-AUTH-009.
3. Set OnBehalfOf only from a verified grant.
4. Set CustomerContext by the interim rule of OQ-28.

## Expected Output

Filled principal fields.

## Testing Requirements

Table test for all caller types and party types.

## Completion Criteria

The table matches FR-043.
