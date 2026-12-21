# EPIC-003 Endpoint protection and error responses

| Field | Value |
|---|---|
| ID | EPIC-003 |
| Related specifications | SPEC-AUTH-002, SPEC-AUTH-005, SPEC-AUTH-006, SPEC-AUTH-008 |
| Related SRS requirements | SDK-AUTH-FR-005, SDK-AUTH-FR-006, SDK-AUTH-FR-023, SDK-AUTH-FR-024, SDK-AUTH-FR-050, SDK-AUTH-FR-051, SDK-AUTH-FR-052 |
| Dependencies | EPIC-001, EPIC-002 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P3 |

## Business Value

A forgotten marker never opens an endpoint, and callers always get the same clear refusal.

## Description

Default protection, the public read exception and the five refusal responses.

## Objectives

- Protect every endpoint by default
- Make public endpoints visible
- Reveal no reason to the caller

## Scope

SPEC-AUTH-005 and SPEC-AUTH-006.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- The caller table of SPEC-AUTH-006 passes for minimal APIs and controllers
- All 401 bodies are the same except for the correlation ID

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-017](Stories/US-017-Default-Protection/Story.md) | Protect every endpoint by default | P3 | Must | 3 |
| [US-018](Stories/US-018-Public-Read/Story.md) | Allow controlled public reading | P3 | Must | Not estimated: blocked by OQ-05, OQ-06 |
| [US-047](Stories/US-047-Common-Error-Envelope/Story.md) | Use the common error envelope | P3 | Must | Not estimated: blocked by OQ-03 |
