# TASK-003 Request repository, feed and agent access

| Field | Value |
|---|---|
| ID | TASK-003 |
| Parent Story | [US-001](../Story.md) Close blocking decisions and get access |
| Type | CI/CD |
| Projects or packages | Azure DevOps project |
| Specifications | SPEC-AUTH-001, SPEC-AUTH-002 |
| Depends on | None |

## Detailed Description

Ask the platform team for what the pipeline needs.

## Technical Implementation Steps

1. Request the Git repository for the Auth SDK.
2. Request read access to the template repository and the `adafsa-sdk` feed.
3. Ask for the Auth pipeline to be authorized on the existing `adafsa-nuget` environment and on the template repository, and confirm Feed Publisher rights for the build identity.
4. Request a DEV and a TEST identity tenant registration.

## Expected Output

Working access, or a ticket per missing item.

## Testing Requirements

Clone the repository and restore one package from the feed.

## Completion Criteria

Each item is available or has a ticket with a date.
