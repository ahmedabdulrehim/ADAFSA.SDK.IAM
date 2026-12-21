# TASK-048 Add start-up checks and list

| Field | Value |
|---|---|
| ID | TASK-048 |
| Parent Story | [US-018](../Story.md) Allow controlled public reading |
| Type | Security |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authorization` |
| Specifications | SPEC-AUTH-006 |
| Depends on | TASK-047 |

## Detailed Description

Make public endpoints visible and narrow.

## Technical Implementation Steps

1. Add inspector rules for methods other than GET and HEAD, for missing method limits and for a combined permission marker.
2. Write one log entry per PublicRead endpoint.

## Expected Output

Three rules and the list.

## Testing Requirements

One failing start per rule and one start with two valid endpoints.

## Completion Criteria

The log entries contain method, route and type.
