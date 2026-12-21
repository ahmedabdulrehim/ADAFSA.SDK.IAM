# SPEC-AUTH-010 Asserted end-user from TAMM

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-010

## 2. Feature Name

Asserted end-user from TAMM

## 3. Purpose

Let a trusted TAMM client name the end-user behind its call, without treating that user as signed in to UDP.

## 4. Business Context

TAMM is a channel. Some TAMM services call UDP on behalf of a person who signed in at TAMM. UDP needs to know that person, but must not trust any other client that makes the same claim.

## 5. Scope

### In scope

- The trust gate per client.
- The AssertedUser model and its assurance mapping.
- Logging of refused assertions.

### Out of scope

- TAMM token exchange, excluded by DR-06.
- The trust agreement (dependency 13).
- The transport and integrity protection of the assertion. The SRS does not define them (OQ-09).

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-015 | Must | For calls from a registered TAMM client, the SDK shall expose an end-user asserted by that client separately from the authenticated caller, and only when the client is configured as trusted for assertion. The asserted user shall carry the TAMM verification level and login method, mapped to AssuranceLevel (Verified, or Basic when Non-Verified or absent). |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Assertion reader | Takes the assertion from the request. Interface only until OQ-09 is answered |
| Trust gate | Compares ClientId with `Auth.AssertedUser.TrustedClients` |
| Assertion mapper | Maps verification level and login method |

## 9. Architecture Interactions

The gate runs directly after principal mapping, at step 4 of the decision order. The result is stored in the AssertedUser field of the principal. The principal stays ExternalSystem.

## 10. Public API Contracts

`UdpPrincipal.AssertedUser`: read-only, empty unless a trusted client sent a valid assertion.

## 11. Data Contracts

| Field | Rule |
|---|---|
| Identifier | Format open (OQ-09) |
| AssuranceLevel | TAMM level Verified gives Verified; Non-Verified or absent gives Basic |
| IdentityProvider | TAMM login method |

## 12. Security Requirements

- The trusted list is empty by default, so the feature is off.
- The asserted user never replaces the subject and never satisfies a role, scope or assurance requirement (OQ-27).
- An assertion is the only identity input outside the token and delegation. It is accepted only behind the trust gate (FR-026).
- The feature must not be enabled before OQ-09 is answered and the trust agreement exists.

## 13. Authorization Requirements

The TAMM client needs its own application role for the permission. The assertion adds no rights.

## 14. Validation Rules

- The caller must be an ExternalSystem whose ClientId is in the trusted list.
- An assertion that cannot be read counts as not trusted.

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| Assertion from a client not in the list | 403 `AUTH_FORBIDDEN`; assertion not exposed; logged | VE-014 |
| Unreadable assertion from a trusted client | 403 `AUTH_FORBIDDEN` (proposal) | - |

## 16. Edge Cases

- A trusted client sends no assertion: the request continues with an empty AssertedUser.
- A User or Service caller sends an assertion: refuse.
- TAMM sends a level above Verified: treat it as Verified.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md)
- Needed by: no other specification
- External: DEP-13

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-010-01 | SDK-AUTH-FR-015 | An assertion from a client not in the trusted list is rejected with 403. |
| AC-010-02 | SDK-AUTH-FR-015 | With the default configuration, every assertion is rejected. |
| AC-010-03 | SDK-AUTH-FR-015 | For a trusted client the principal stays ExternalSystem and AssertedUser is separate. |
| AC-010-04 | SDK-AUTH-FR-015 | A Non-Verified or missing TAMM level gives Basic. |

## 19. Unit Testing Scenarios

- Trust gate with empty list, listed client and unlisted client.
- Level mapping.

## 20. Integration Testing Scenarios

- A trusted client with an assertion, using the transport decided in OQ-09.

## 21. Negative Testing Scenarios

- A user token with an assertion.
- An assertion that names a High level.
- A permission that needs Verified, where only the asserted user has that level.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-015 (p. 36) |
| SDK share of Part A | SS-IAM-FR-041 |
| Validation and error rules | SDK-AUTH-VE-014 |
| Design proposals used | DP-03 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-09 | Transport and protection of the asserted end-user | Blocks FR-015 | Build the trust gate and the model only. Keep the feature off. |
| OQ-27 | Assurance of application callers and asserted users | Before FR-021 acceptance | Literal reading: 403 for application callers. The asserted level never satisfies a requirement. |
| OQ-28 | Audit actor for asserted users; CustomerContext for staff | Before FR-043 acceptance | Audit actor stays Integration. CustomerContext is empty outside the Customer pool. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Accept TAMM user tokens | Excluded by DR-06 and SS-IAM-FR-041 |
| Define a header now | Would invent a security contract with another organization |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Without integrity protection, anyone with the TAMM client token could assert any user | Security | Off by default; no release before OQ-09 | R-09 |
