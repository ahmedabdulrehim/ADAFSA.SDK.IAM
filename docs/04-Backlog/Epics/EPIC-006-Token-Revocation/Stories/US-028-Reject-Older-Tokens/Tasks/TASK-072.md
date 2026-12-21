# TASK-072 Implement the event consumer

| Field | Value |
|---|---|
| ID | TASK-072 |
| Parent Story | [US-028](../Story.md) Reject tokens issued before a revocation event |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Revocation` |
| Specifications | SPEC-AUTH-011 |
| Depends on | Stories US-012, US-016, US-030 |

## Detailed Description

Reads RoleAssignmentChanged and IdentityDisabled through the Messaging adapter.

## Technical Implementation Steps

1. Create `RevocationEventConsumer.cs`.
2. Do not register it when `Auth.Revocation.Enabled` is false.
3. Turn the event subject into the SubjectId form decided in OQ-14.
4. Apply the event to the own memory at once.
5. Add one entry per event to the shared cache and never change an entry.
6. Complete the message only after the shared write worked.
7. Report events without subject or time as failed.
8. Store the time of the last successful receive.

## Expected Output

Consumer that writes to the shared cache.

## Testing Requirements

Repeated, unordered and broken events; failed shared write.

## Completion Criteria

Every event without subject or time is reported as failed.
