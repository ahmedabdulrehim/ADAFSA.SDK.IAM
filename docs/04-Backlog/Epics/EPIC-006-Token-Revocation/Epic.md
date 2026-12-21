# EPIC-006 Token revocation

| Field | Value |
|---|---|
| ID | EPIC-006 |
| Related specifications | SPEC-AUTH-011 |
| Related SRS requirements | SDK-AUTH-FR-008 |
| Dependencies | EPIC-001, EPIC-002 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P6 |

## Business Value

A removed role or a blocked account stops working in every service within 5 minutes, not after an hour.

## Description

Consume identity events and refuse older tokens.

## Objectives

- Meet the five-minute limit for the SDK's share
- Add no remote call to the request path
- Show late events

## Scope

SPEC-AUTH-011.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- Two instances refuse an old token within the limit
- Late events change health to degraded

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-028](Stories/US-028-Reject-Older-Tokens/Story.md) | Reject tokens issued before a revocation event | P6 | Must | Not estimated: blocked by OQ-02, OQ-14, OQ-15, OQ-16 |
| [US-029](Stories/US-029-Late-Events-and-Outages/Story.md) | Show late events and cache outages | P6 | Must | Not estimated: blocked by OQ-16 |
