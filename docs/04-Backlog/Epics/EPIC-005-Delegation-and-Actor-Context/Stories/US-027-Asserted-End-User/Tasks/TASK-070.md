# TASK-070 Implement the assertion reader

| Field | Value |
|---|---|
| ID | TASK-070 |
| Parent Story | [US-027](../Story.md) Accept end-users named by TAMM |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/AssertedUser` |
| Specifications | SPEC-AUTH-010 |
| Depends on | TASK-069 |

## Detailed Description

Reads and checks the assertion as decided in OQ-09.

## Technical Implementation Steps

1. Write the decided format and protection into SPEC-AUTH-010 first.
2. Create `AssertionReader.cs`.
3. Refuse unreadable or changed assertions.

## Expected Output

Reader for the agreed transport.

## Testing Requirements

Valid, changed, expired and unreadable assertion.

## Completion Criteria

A security review of the transport is signed.
