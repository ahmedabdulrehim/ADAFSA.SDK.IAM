# TASK-032 Create mapping profiles and mapper

| Field | Value |
|---|---|
| ID | TASK-032 |
| Parent Story | [US-012](../Story.md) Map claims to one principal |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Principal` |
| Specifications | SPEC-AUTH-004 |
| Depends on | TASK-031 |

## Detailed Description

Claim names come from settings, with Entra defaults.

## Technical Implementation Steps

1. Create `ClaimsMappingProfile.cs` with the two default profiles of SRS 12.3.
2. Create `PrincipalMapper.cs`.
3. Fail with reason `mapping` if a required field is missing.
4. Set IdentityPool from the issuer setting.
5. Take `TokenIdHash` and `DisplayName` from the interim rule of OQ-18 until it is answered.

## Expected Output

Mapper and profiles.

## Testing Requirements

One test per field and profile, plus missing required fields.

## Completion Criteria

All fields of SRS 12.2 are covered except those of US-025 and US-027.
