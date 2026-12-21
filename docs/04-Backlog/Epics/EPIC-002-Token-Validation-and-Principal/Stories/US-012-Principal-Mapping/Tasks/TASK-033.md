# TASK-033 Scan for provider claims and test headers

| Field | Value |
|---|---|
| ID | TASK-033 |
| Parent Story | [US-012](../Story.md) Map claims to one principal |
| Type | Security |
| Projects or packages | Unit and integration tests |
| Specifications | SPEC-AUTH-004 |
| Depends on | TASK-032 |

## Detailed Description

Protect FR-010 and FR-026.

## Technical Implementation Steps

1. Add a source test that fails when `oid`, `tid`, `scp` or `roles` is read in the reference service.
2. Send identity, role and tenant headers on a valid request.
3. Check that the principal does not change.

## Expected Output

Scan test and header tests.

## Testing Requirements

A sample file with a claim read fails the scan.

## Completion Criteria

Both tests run in the solution test run.
