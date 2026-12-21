# TASK-093 Complete log events and metrics

| Field | Value |
|---|---|
| ID | TASK-093 |
| Parent Story | [US-036](../Story.md) Log refusals and count outcomes |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Telemetry` |
| Specifications | SPEC-AUTH-014 |
| Depends on | Stories US-021, US-028, US-033, US-035 |

## Detailed Description

Fill the two tables of SPEC-AUTH-014 section 11.

## Technical Implementation Steps

1. Add the missing calls in validation, mapping, authorization, delegation, revocation and outbound code.
2. Use `unknown` for issuers that are not configured.
3. Write successful sign-ins only if the setting is on.

## Expected Output

All events and metrics.

## Testing Requirements

One test per refusal outcome checks exactly one record. One test per metric checks name and labels.

## Completion Criteria

Both tables are covered.
