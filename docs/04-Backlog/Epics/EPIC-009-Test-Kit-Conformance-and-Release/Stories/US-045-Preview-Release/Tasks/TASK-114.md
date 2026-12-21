# TASK-114 Publish the preview packages

| Field | Value |
|---|---|
| ID | TASK-114 |
| Parent Story | [US-045](../Story.md) Publish a preview for pilot teams |
| Type | CI/CD |
| Projects or packages | `adafsa-sdk` feed |
| Specifications | SPEC-AUTH-001 |
| Depends on | Stories US-003, US-004, US-006, US-013, US-017, US-020, US-022, US-032 |

## Detailed Description

The first real publication, with the evidence that the template asks for.

## Technical Implementation Steps

1. Run the pipeline with publishing on.
2. Give the approver tests, skip warnings, scan results, packages and SBOM.
3. Set the package description "preview, not for production" in the three project files and commit it before the run.
4. Write the release notes into `PackageReleaseNotes` and `docs/release-notes.md`, with missing features, interim rules, unsigned status and the refusal of application tokens until OQ-05 (DP-21).

## Expected Output

Three packages in the feed.

## Testing Requirements

Compare the hashes of the feed with the run.

## Completion Criteria

All packages have the same version.
