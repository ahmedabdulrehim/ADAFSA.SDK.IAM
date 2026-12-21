# TASK-011 Add public API snapshots

| Field | Value |
|---|---|
| ID | TASK-011 |
| Parent Story | [US-004](../Story.md) Stop unwanted dependencies and API breaks |
| Type | Testing |
| Projects or packages | `tests/ADAFSA.Sdk.Auth.UnitTests` |
| Specifications | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-013 |
| Depends on | Stories US-002 |

## Detailed Description

One approved file per packable project (TPL-12, TPL-I11).

## Technical Implementation Steps

1. Generate the public surface of each assembly in a test.
2. Compare with `PublicApi.approved.txt` in the project folder.
3. Describe in `docs/contributing.md` how to approve a change.

## Expected Output

Three approved files and one test per package.

## Testing Requirements

Change a public member on a branch and see the test fail.

## Completion Criteria

The template's API gate runs against the three files.
