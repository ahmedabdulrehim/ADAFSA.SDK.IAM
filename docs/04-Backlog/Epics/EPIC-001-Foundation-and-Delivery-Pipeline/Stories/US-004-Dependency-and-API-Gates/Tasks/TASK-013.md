# TASK-013 Ban blocking calls and scan for own token code

| Field | Value |
|---|---|
| ID | TASK-013 |
| Parent Story | [US-004](../Story.md) Stop unwanted dependencies and API breaks |
| Type | Security |
| Projects or packages | `BannedSymbols.txt`, unit tests |
| Specifications | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-013 |
| Depends on | Stories US-002 |

## Detailed Description

Enforce NFR-004 and SEC-001 in the build.

## Technical Implementation Steps

1. Add `Task.Wait`, `Task<T>.Result` and `GetAwaiter().GetResult()` to `BannedSymbols.txt`.
2. Add a source test that fails on `System.Security.Cryptography` signing types and manual token splitting in `src/`, with an allow-list for hashing the token identifier.
3. Exclude the test kit from the signing rule, because it creates test keys.

## Expected Output

Banned symbol file and source test.

## Testing Requirements

One negative sample for each rule.

## Completion Criteria

The build fails for each sample.
