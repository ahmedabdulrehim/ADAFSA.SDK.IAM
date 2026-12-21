# EPIC-005 Delegation and actor context

| Field | Value |
|---|---|
| ID | EPIC-005 |
| Related specifications | SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-009, SPEC-AUTH-010, SPEC-AUTH-013 |
| Related SRS requirements | SDK-AUTH-FR-015, SDK-AUTH-FR-021, SDK-AUTH-FR-035, SDK-AUTH-FR-040, SDK-AUTH-FR-041, SDK-AUTH-FR-042, SDK-AUTH-FR-043, SDK-AUTH-FR-044, SDK-AUTH-FR-045 |
| Dependencies | EPIC-001, EPIC-002, EPIC-003, EPIC-004, EPIC-007 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P5 |

## Business Value

People can act for a company or another person, and every record shows who acted and for whom.

## Description

Verify the acting-for context, show actor and represented party, carry them into message handling, and accept end-users named by trusted TAMM clients.

## Objectives

- Refuse every unchecked context
- Stop revoked grants on the next request after the event
- Give audit one source for the actor

## Scope

SPEC-AUTH-008, SPEC-AUTH-009 and SPEC-AUTH-010.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- No test can reach an endpoint with an unchecked context
- Audit data in a consumer shows the original actor

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-023](Stories/US-023-Verify-Acting-For/Story.md) | Verify who the user acts for | P5 | Must | Not estimated: blocked by OQ-10, OQ-11 |
| [US-024](Stories/US-024-Grant-Cache-and-Revocation/Story.md) | Cache grants and drop revoked ones | P5 | Should | Not estimated: blocked by OQ-02, OQ-11 |
| [US-025](Stories/US-025-Actor-Context/Story.md) | Show who acted and for whom | P5 | Must | 3 |
| [US-026](Stories/US-026-Actor-in-Message-Consumers/Story.md) | Keep the actor in message handling | P5 | Must | Not estimated: blocked by OQ-02, OQ-29 |
| [US-027](Stories/US-027-Asserted-End-User/Story.md) | Accept end-users named by TAMM | P5 | Must | Not estimated: blocked by OQ-05, OQ-09 |
