# TASK-014 Create the settings model

| Field | Value |
|---|---|
| ID | TASK-014 |
| Parent Story | [US-005](../Story.md) Read and check the Auth settings |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Configuration` |
| Specifications | SPEC-AUTH-002, SPEC-AUTH-003 |
| Depends on | Stories US-002 |

## Detailed Description

Typed classes for the `Auth` section with the SRS defaults.

## Technical Implementation Steps

1. Create `AuthOptions.cs` with nested classes for issuers, claims mapping, keys, assurance, outbound, delegation, asserted user, revocation, resilience, performance and logging.
2. Set the defaults of SPEC-AUTH-002 section 11.
3. Bind from `IConfiguration`, section `Auth`.

## Expected Output

Settings classes.

## Testing Requirements

One test compares every default with the SRS table.

## Completion Criteria

All settings of SRS 14.2 exist with the right default.
