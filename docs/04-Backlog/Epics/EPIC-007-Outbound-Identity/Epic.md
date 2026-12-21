# EPIC-007 Outbound identity

| Field | Value |
|---|---|
| ID | EPIC-007 |
| Related specifications | SPEC-AUTH-012 |
| Related SRS requirements | SDK-AUTH-FR-030, SDK-AUTH-FR-031, SDK-AUTH-FR-032, SDK-AUTH-FR-033, SDK-AUTH-FR-034, SDK-AUTH-NFR-002 |
| Dependencies | EPIC-001, EPIC-002 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P4 |

## Business Value

Services call each other with the right identity and without stored secrets.

## Description

Workload credential, named outbound clients and on-behalf-of.

## Objectives

- Use no secrets
- Keep user tokens inside UDP

## Scope

SPEC-AUTH-012. The resilience base of SPEC-AUTH-013 is in EPIC-001, and its proof is in EPIC-009.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- The reference service calls a second service with on-behalf-of
- No external client can get a user token

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-031](Stories/US-031-Workload-Credential/Story.md) | Use a workload identity without secrets | P4 | Must | Not estimated: blocked by OQ-02 |
| [US-032](Stories/US-032-Named-Outbound-Clients/Story.md) | Call other services through named clients | P4 | Must | 5 |
| [US-033](Stories/US-033-On-Behalf-Of-and-Forward/Story.md) | Call other services for the user | P4 | Must | Not estimated: blocked by OQ-35 |
