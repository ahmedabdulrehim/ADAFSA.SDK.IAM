# TASK-101 Implement token and principal builders

| Field | Value |
|---|---|
| ID | TASK-101 |
| Parent Story | [US-039](../Story.md) Create test tokens without a real tenant |
| Type | Implementation |
| Projects or packages | `src/ADAFSA.Sdk.Auth.TestKit` |
| Specifications | SPEC-AUTH-015 |
| Depends on | TASK-100 |

## Detailed Description

Builders with valid defaults.

## Technical Implementation Steps

1. Create `TestTokenBuilder.cs` for all caller types, roles, scopes, levels and units.
2. Add the broken variants.
3. Create `TestPrincipalBuilder.cs` for tests without HTTP.
4. Refuse impossible combinations.

## Expected Output

Two builders and API snapshot.

## Testing Requirements

One test per option.

## Completion Criteria

Each reason category of SPEC-AUTH-003 can be created.
