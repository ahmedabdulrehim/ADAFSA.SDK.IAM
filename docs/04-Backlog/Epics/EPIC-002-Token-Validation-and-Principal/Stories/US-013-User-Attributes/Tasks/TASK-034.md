# TASK-034 Implement the value rules

| Field | Value |
|---|---|
| ID | TASK-034 |
| Parent Story | [US-013](../Story.md) Map assurance level, unit and provider |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth/Principal` |
| Specifications | SPEC-AUTH-004 |
| Depends on | Stories US-012 |

## Detailed Description

Rules are data in the profile, not code per provider.

## Technical Implementation Steps

1. Add an ordered list of claim value to level in `ClaimsMappingProfile.cs`.
2. Use the highest matching level and Basic as default.
3. Map OrgUnitId only for the Workforce pool.
4. Map the identity provider if present.

## Expected Output

Extended profile and mapper.

## Testing Requirements

Table test for `acr` and `amr` values, unknown values and letter case.

## Completion Criteria

Each row of the SRS 12.3 assurance table has a passing test with the literal values of OQ-17.
