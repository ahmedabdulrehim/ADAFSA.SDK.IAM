# EPIC-004 Permission-based authorization

| Field | Value |
|---|---|
| ID | EPIC-004 |
| Related specifications | SPEC-AUTH-007 |
| Related SRS requirements | SDK-AUTH-FR-020, SDK-AUTH-FR-021, SDK-AUTH-FR-022, SDK-AUTH-FR-025, SDK-AUTH-FR-027, SDK-AUTH-FR-028 |
| Dependencies | EPIC-002, EPIC-003 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P3 |

## Business Value

Service teams protect operations by name, and role changes do not need code changes on endpoints.

## Description

Named permissions, seven standard requirements, resource checks and step-up.

## Objectives

- Enforce every requirement type
- Keep one decision order
- Keep the open step-up conflict in one place

## Scope

SPEC-AUTH-007. The check with the delegation resolver is in EPIC-005.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- Every row of the decision table has a test
- All criteria of SPEC-AUTH-007 pass

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-019](Stories/US-019-Declare-Permissions/Story.md) | Declare permissions and protect endpoints | P3 | Must | 5 |
| [US-020](Stories/US-020-Standard-Requirements/Story.md) | Use standard requirement types | P3 | Must | 5 |
| [US-021](Stories/US-021-Step-Up-and-Privileged/Story.md) | Ask for stronger sign-in | P3 | Must | Not estimated: blocked by OQ-04 |
| [US-022](Stories/US-022-Resource-Authorization/Story.md) | Check access to a single resource | P3 | Must | 3 |
