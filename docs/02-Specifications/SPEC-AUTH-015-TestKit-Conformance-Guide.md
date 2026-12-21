# SPEC-AUTH-015 Test kit, conformance and developer guide

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-015

## 2. Feature Name

Test kit, conformance and developer guide

## 3. Purpose

Let teams test every access path without real accounts, prove that the identity product can be replaced, and explain how to use the SDK.

## 4. Business Context

Real test accounts are slow to obtain and limited to one tenant. A test kit lets each team test roles and levels from the first day. The conformance suite is the evidence for product independence.

## 5. Scope

### In scope

- Test issuer, token builder and principal builders.
- Fakes for the resolver, cache and events.
- The conformance suite with a second issuer.
- The developer guide and the reference service.

### Out of scope

- Test accounts in real tenants.
- End-to-end tests of consuming services.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-070 | Must | The SDK shall provide a test kit with a test token issuer and principal builders for unit and integration tests, so tests cover authorization paths without real IAM accounts. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-008 | Should | A developer shall be able to protect a new service by following the developer guide, without IAM-specific knowledge. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Test issuer | In-process OpenID Connect metadata, keys and tokens, including key rollover and outage |
| Token builder | Valid and deliberately broken tokens |
| Principal builder | Principals for unit tests without HTTP |
| Conformance suite | The same scenarios against two issuers |
| Developer guide | Setup, requirement types, outbound modes, errors and operations |

## 9. Architecture Interactions

Tests switch the test issuer on through `Auth.TestIssuer`, never through `Auth.Issuers[]` (DP-22). From there on, the SDK treats it like any other issuer. No switch in the SDK turns validation off.

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `UdpAuthTestKit` | TestKit | Creates test issuers, tokens and principals |

The kit offers: any principal type, role, scope, level, unit and pool; expired, wrong-audience, wrong-key and ID tokens; key rollover; metadata outage; fake resolver; fake revocation events.

## 11. Data Contracts

Conformance profile of the second issuer: different claim names for subject, tenant, client, roles, scopes and level. This shows that mapping is only configuration. The suite also gets a workload token from the second issuer. On-behalf-of against another product is not covered (OQ-32).

## 12. Security Requirements

- The test issuer cannot run in UAT, PROD or DR (SEC-003, guard in SPEC-AUTH-002).
- The issuer name is reserved. The guard refuses it in `Auth.Issuers[]`, whatever class is given.
- Keys are created at run time and never stored in the repository.
- SEC-001 says the SDK must not issue tokens, and SS-IAM-FR-010 allows no other issuer. FR-070 requires a test issuer. Interim rule (OQ-36): it lives only in the test kit package, works only in DEV and TEST and uses the Microsoft token handler.
- Production packages do not reference the test kit.

## 13. Authorization Requirements

None.

## 14. Validation Rules

- The token builder uses valid defaults, so that a test states only what it wants to change.
- Test metadata is served over HTTPS or through an in-process handler, so SEC-004 stays active in tests.

## 15. Error Handling

The kit raises clear errors for impossible combinations, for example a customer principal with an organizational unit.

## 16. Edge Cases

- Tests in parallel use separate issuers.
- Tests need a controlled clock for expiry and key age.
- Conformance runs on the template's Ubuntu agent without network access to a tenant.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md)
- Needed by: no other specification
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-015-01 | SDK-AUTH-FR-070 | A unit test issues a token for any principal type and permission set. |
| AC-015-02 | SDK-AUTH-FR-070 | Each refusal of the decision table in SPEC-AUTH-007 can be produced with the kit. |
| AC-015-03 | SDK-AUTH-NFR-008 | A developer without IAM knowledge protects a new service by following the guide alone. |

## 19. Unit Testing Scenarios

- Builder defaults and each broken-token option.

## 20. Integration Testing Scenarios

- The whole conformance suite for both issuers.
- The guide's code samples compile and run in the reference service.

## 21. Negative Testing Scenarios

- The test kit's issuer configured with environment PROD: the service fails at start-up.
- A production package that references the test kit: the dependency test fails.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-070 (p. 44), SDK-AUTH-NFR-008 (p. 44) |
| SDK share of Part A | - |
| Validation and error rules | - |
| Design proposals used | DP-01, DP-17, DP-20, DP-22 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-32 | Second issuer and performance baseline | Blocks NFR-001 acceptance | In-process second issuer with different claim names (DP-17). Record the test machine with each result. |
| OQ-36 | Test issuer against the single-issuer rule | Before test kit release | Yes, in DEV and TEST only. The issuer lives in the test kit package and uses the Microsoft libraries. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| A switch that disables authentication in tests | Would not test the real path and could reach production |
| A real second product in the pipeline | Needs infrastructure and secrets; may be added after OQ-32 |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| In-process issuers do not prove compatibility with a real product | Failure | A real second product after OQ-32 | - |
| The test issuer reaches production | Security | Reserved name and environment guard (DP-22) | - |
