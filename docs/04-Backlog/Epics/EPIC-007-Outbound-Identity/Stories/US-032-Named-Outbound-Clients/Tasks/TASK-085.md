# TASK-085 Check external clients at start-up

| Field | Value |
|---|---|
| ID | TASK-085 |
| Parent Story | [US-032](../Story.md) Call other services through named clients |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Configuration` |
| Specifications | SPEC-AUTH-012 |
| Depends on | TASK-083 |

## Detailed Description

The rules of SPEC-AUTH-012 section 14.

## Technical Implementation Steps

1. Add a validator for outbound clients.
2. Refuse Forward and OnBehalfOf for External.
3. Refuse missing audiences.
4. Attach no token to an external client without a mode.

## Expected Output

Four start-up rules.

## Testing Requirements

One failing start per rule.

## Completion Criteria

VE-011 and FR-034 are covered.
