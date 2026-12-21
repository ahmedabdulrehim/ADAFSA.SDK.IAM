# EPIC-002 Token validation and principal

| Field | Value |
|---|---|
| ID | EPIC-002 |
| Related specifications | SPEC-AUTH-003, SPEC-AUTH-004, SPEC-AUTH-005 |
| Related SRS requirements | SDK-AUTH-FR-001, SDK-AUTH-FR-002, SDK-AUTH-FR-003, SDK-AUTH-FR-004, SDK-AUTH-FR-010, SDK-AUTH-FR-011, SDK-AUTH-FR-012, SDK-AUTH-FR-013, SDK-AUTH-FR-014, SDK-AUTH-FR-016, SDK-AUTH-FR-017, SDK-AUTH-FR-026, SDK-AUTH-FR-050, SDK-AUTH-FR-052, SDK-AUTH-NFR-003 |
| Dependencies | EPIC-001 (through the stories; see the [Epic-Dependency-Map](../../Epic-Dependency-Map.md)) |
| Phases | P2 |

## Business Value

Every service accepts the same valid tokens and knows the caller in the same form, whatever identity product is used.

## Description

Validate access tokens of several issuers, manage signing keys and map claims to one principal.

## Objectives

- Reject every invalid token
- Keep working through key changes and short outages
- Hide provider claims from services

## Scope

SPEC-AUTH-003 except the performance proof, and SPEC-AUTH-004 except the conformance proof.

Out of scope: the points listed as out of scope in those specifications, and everything in the [Out-of-Scope-Register](../../../01-Requirements-Analysis/Out-of-Scope-Register.md).

## Success Criteria

- All criteria of SPEC-AUTH-003 and 004 in this epic pass
- The reference service reads no provider claims

## Child Stories

| Story | Title | Phase | Priority | Story points |
|---|---|---|---|---|
| [US-008](Stories/US-008-Validate-Access-Tokens/Story.md) | Validate tokens of one issuer | P2 | Must | 5 |
| [US-009](Stories/US-009-Several-Issuers/Story.md) | Trust several issuers at once | P2 | Must | 3 |
| [US-010](Stories/US-010-Access-Tokens-Only/Story.md) | Accept only access tokens | P2 | Must | 3 |
| [US-011](Stories/US-011-Signing-Key-Lifecycle/Story.md) | Survive key changes and issuer outages | P2 | Must | 5 |
| [US-012](Stories/US-012-Principal-Mapping/Story.md) | Map claims to one principal | P2 | Must | 5 |
| [US-013](Stories/US-013-User-Attributes/Story.md) | Map assurance level, unit and provider | P2 | Must | 3 |
| [US-014](Stories/US-014-Application-Callers/Story.md) | Recognise services and external systems | P2 | Must | Not estimated: blocked by OQ-05 |
| [US-015](Stories/US-015-Principal-Accessor/Story.md) | Read the principal anywhere in the request | P2 | Must | 3 |
