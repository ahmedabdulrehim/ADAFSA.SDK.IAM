# TASK-112 Publish and install the complete version

| Field | Value |
|---|---|
| ID | TASK-112 |
| Parent Story | [US-044](../Story.md) Release the first complete version |
| Type | CI/CD |
| Projects or packages | `adafsa-sdk` feed |
| Specifications | SPEC-AUTH-001 |
| Depends on | TASK-110, TASK-111 |

## Detailed Description

The preview of US-045 proved the way. This run publishes all features.

## Technical Implementation Steps

1. Run the pipeline with publishing on.
2. Give the approver tests, skip warnings, scan results, packages and SBOM.
3. After publication, install the packages in an empty service and call it without a token.
4. Write the release notes with open questions and signing status.
5. Remove the preview text from the package descriptions and use base `0.2` (DP-27).
6. After TASK-009 is merged, switch the template reference to a protected tag (TPL-03).

## Expected Output

Three packages in the feed and release notes.

## Testing Requirements

Installation test from the feed.

## Completion Criteria

The installed packages have the hashes of the run.
