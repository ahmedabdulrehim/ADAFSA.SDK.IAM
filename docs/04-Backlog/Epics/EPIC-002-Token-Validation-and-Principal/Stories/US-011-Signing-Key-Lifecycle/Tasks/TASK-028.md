# TASK-028 Configure metadata refresh

| Field | Value |
|---|---|
| ID | TASK-028 |
| Parent Story | [US-011](../Story.md) Survive key changes and issuer outages |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.AspNetCore/Authentication` |
| Specifications | SPEC-AUTH-003, SPEC-AUTH-005 |
| Depends on | Stories US-009, US-030 |

## Detailed Description

One metadata manager per issuer, using the resilience pipeline.

## Technical Implementation Steps

1. Create `IssuerMetadataManager.cs` around the Microsoft configuration manager.
2. Keep the library defaults for refresh interval and rate limit (OQ-24, DP-25).
3. Set the library's last-known-good lifetime explicitly, because its default is shorter than 24 hours; the 24-hour limit and the 503 come from the key-state tracker of TASK-029.
4. Use the metadata pipeline of US-030.
5. Create `KeyLoader.cs` that loads the keys of all issuers in the background at start and repeats until it succeeds.

## Expected Output

Metadata manager per issuer.

## Testing Requirements

Count metadata calls during rollover and during a flood of unknown keys.

## Completion Criteria

At most one call per refresh interval.
