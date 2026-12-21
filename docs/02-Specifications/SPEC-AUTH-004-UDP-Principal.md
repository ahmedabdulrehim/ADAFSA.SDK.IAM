# SPEC-AUTH-004 UDP principal and claims mapping

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-004

## 2. Feature Name

UDP principal and claims mapping

## 3. Purpose

Turn a validated token into one principal that has the same shape for every identity product.

## 4. Business Context

ADAFSA may replace the identity product. If services read only this principal, a replacement needs new settings, not new code.

## 5. Scope

### In scope

- The principal model and its accessor.
- Claims mapping profiles, including the default Entra profile.
- Principal type, identity key, tenant, unit, assurance level and provider.
- Ignoring identity headers.

### Out of scope

- Actor, OnBehalfOf and CustomerContext rules (SPEC-AUTH-009).
- The asserted user (SPEC-AUTH-010).
- Business tenants. Services get them from their own data (FR-016).

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-010 | Must | The SDK shall map each validated token to the UDP principal (chapter Data Requirements) using the claims mapping profile of its issuer. Service code shall use only the UDP principal and shall not read provider-specific claims. |
| SDK-AUTH-FR-011 | Must | The SDK shall expose the current principal through an injectable accessor that works in HTTP requests and in background processing started by a request. |
| SDK-AUTH-FR-012 | Must | The UDP principal shall state the principal type: User, Service (UDP workload) or ExternalSystem (registered external client). |
| SDK-AUTH-FR-013 | Must | Identity and authorization decisions shall use the immutable subject identifier qualified by its issuer. E-mail address, user principal name, phone number and display name shall not be used as identity keys. |
| SDK-AUTH-FR-014 | Must | The UDP principal shall carry the identity tenant identifier of the issuer (Entra tid) as a separate field. |
| SDK-AUTH-FR-016 | Must | The principal shall expose the identity tenant only. A business tenant (for example an establishment or emirate scope) shall not be derived from token claims; services obtain it from their own data or the delegation context. |
| SDK-AUTH-FR-017 | Must | The UDP principal shall expose the organizational-unit identifier of a workforce user (OrgUnitId) from the orgUnit claim, so consumers do not read the claim directly. |
| SDK-AUTH-FR-026 | Must | The SDK shall build the principal only from the validated token and verified delegation. Identity, role or tenant headers set by API Management, a BFF or any caller shall be ignored. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-007 | Must | Replacing the IAM product with another OpenID Connect provider issuing JWT access tokens shall need only configuration changes (issuers, audiences, claims mapping profile), proven by conformance tests against a second issuer. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Claims mapping profile | Names the claim for each principal field and the value rules for assurance and principal type |
| Principal mapper | Builds the principal from validated claims and the issuer settings |
| Principal accessor | Gives the current principal to request code and to work started by the request |

## 9. Architecture Interactions

The mapper runs after validation. The revocation check follows, because it needs the SubjectId, and then authorization. Its inputs are the validated claims, the issuer's settings and its profile. It never reads request headers.

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `UdpPrincipal` | Core | Immutable. Fields below |
| `IUdpPrincipalAccessor.Current` | Core | The current principal, or none outside a request context |
| `PrincipalType` | Core | `User`, `Service`, `ExternalSystem` |
| `IdentityPool` | Core | `Workforce`, `Customer` |
| `AssuranceLevel` | Core | `Basic`, `Verified`, `High`, in rising order |

## 11. Data Contracts

Principal (SRS 12.2) and default Entra profile (SRS 12.3):

| Field | Required | Workforce claim | Customer claim |
|---|---|---|---|
| SubjectId | Yes | `oid`, qualified by issuer | `oid`, qualified by issuer |
| IdentityTenantId | Yes | `tid` | `tid` |
| PrincipalType | Yes | `idtyp` (app) or presence of `scp` | presence of `scp` |
| IdentityPool | For User | Issuer setting | Issuer setting |
| ClientId | Yes | `azp` or `appid` | `azp` |
| Roles | No | `roles` | `roles` |
| Scopes | No | `scp` | `scp` |
| OrgUnitId | No | `orgUnit` | Not mapped |
| AssuranceLevel | No | `amr`: MFA is Verified, phishing-resistant is High | `acr`: Basic, Verified or High |
| IdentityProvider | No | `idp`, if federated | `idp` |
| DisplayName | No | Interim: `name` (OQ-18) | Interim: `name` (OQ-18) |
| TokenIdHash | Yes | Interim: SHA-256 of `uti` (OQ-18) | Interim: SHA-256 of `uti` (OQ-18) |
| Actor, OnBehalfOf, CustomerContext | No | SPEC-AUTH-009 | SPEC-AUTH-009 |
| AssertedUser | No | SPEC-AUTH-010 | SPEC-AUTH-010 |

There is no business-tenant field.

The mapper also records inside the SDK whether the caller is a channel client. SPEC-AUTH-006 reads this fact. Its public principal type and actor type are open (OQ-05).

## 12. Security Requirements

- Identity decisions use SubjectId only. E-mail, user principal name, phone number and display name are never keys.
- Headers such as `X-User-Id` have no effect.
- The principal does not expose the raw token or unmapped claims.

## 13. Authorization Requirements

The principal supplies the facts. SPEC-AUTH-007 decides.

## 14. Validation Rules

- A missing required field makes the token unusable: 401, reason `mapping` (interim rule, OQ-18).
- A missing or unknown assurance value is Basic.
- An `orgUnit` claim in a customer token is ignored.
- An application token that matches no rule for Service, ExternalSystem or channel client is refused (DP-21, OQ-05).

## 15. Error Handling

Mapping failure gives the generic 401 of SPEC-AUTH-005. The log names the missing field, not its value.

## 16. Edge Cases

- The same `oid` from two issuers gives two different SubjectId values.
- `scp` holds several values separated by spaces; `roles` may be one string or a list.
- Assurance names in a different letter case. Compare without case.
- A background task that outlives the request still reads the principal, but no raw token (DP-18).
- Parallel requests must never see each other's principal.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md)
- Needed by: [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-009](SPEC-AUTH-009-Actor-Context.md), [SPEC-AUTH-010](SPEC-AUTH-010-Asserted-End-User.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-004-01 | SDK-AUTH-FR-010 | A code scan of the reference service finds no reads of `oid`, `tid`, `scp` or `roles` outside the SDK. |
| AC-004-02 | SDK-AUTH-FR-011 | A background task started by a request reads the same SubjectId as the request. |
| AC-004-03 | SDK-AUTH-FR-012 | A client-credential token of a UDP workload yields Service; one of a registered external client yields ExternalSystem. |
| AC-004-04 | SDK-AUTH-FR-013 | Changing a user's e-mail address does not change SubjectId. |
| AC-004-05 | SDK-AUTH-FR-014 | Workforce and customer principals carry different IdentityTenantId values. |
| AC-004-06 | SDK-AUTH-FR-016 | The principal has no business-tenant field. |
| AC-004-07 | SDK-AUTH-FR-017 | A staff principal exposes OrgUnitId; a customer principal has none. |
| AC-004-08 | SDK-AUTH-FR-026 | A request with an `X-User-Id` header of another user is processed as the token's subject. |
| AC-004-09 | SDK-AUTH-NFR-007 | The conformance suite passes with a second issuer that uses other claim names, with configuration changes only. |
| AC-004-10 | SDK-AUTH-FR-010 | A token without a recognised assurance value is mapped to Basic (SS-IAM-FR-016). |

## 19. Unit Testing Scenarios

- Every field for both default profiles.
- Assurance mapping: each value, missing, unknown.
- SubjectId equality across issuers.

## 20. Integration Testing Scenarios

- Accessor in a request, in a task started by it and in two parallel requests.
- Second issuer with a custom profile.

## 21. Negative Testing Scenarios

- Missing `oid`, missing `tid`, empty `azp`.
- Identity, role and tenant headers on a valid request.
- A customer token that carries an `orgUnit` claim.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-010 (p. 35), SDK-AUTH-FR-011 (p. 35), SDK-AUTH-FR-012 (p. 35), SDK-AUTH-FR-013 (p. 36), SDK-AUTH-FR-014 (p. 36), SDK-AUTH-FR-016 (p. 36), SDK-AUTH-FR-017 (p. 37), SDK-AUTH-FR-026 (p. 38), SDK-AUTH-NFR-007 (p. 44) |
| SDK share of Part A | SS-IAM-FR-005, SS-IAM-FR-016, SS-IAM-NFR-005 |
| Validation and error rules | - |
| Design proposals used | DP-05, DP-17, DP-18, DP-20, DP-21 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-09 | Transport and protection of the asserted end-user | Blocks FR-015 | Build the trust gate and the model only. Keep the feature off. |
| OQ-14 | Identity fields and time in revocation events | Blocks FR-008 | Require the qualified form. Treat the timestamp as the time of the change. |
| OQ-17 | Source of the workforce assurance level and orgUnit | Before integration test | Follow the claims map in 12.3. Missing means Basic. The literal `amr` and `acr` values are taken from the token measurement of TASK-004 and confirmed by the IAM team before the integration test. |
| OQ-18 | Claims missing from the claims map | Before principal freeze | TokenIdHash: SHA-256 of the token identifier claim named in the profile (Entra: `uti`). DisplayName: `name`, optional. Reject a token that lacks a required field with 401. |
| OQ-32 | Second issuer and performance baseline | Blocks NFR-001 acceptance | In-process second issuer with different claim names (DP-17). Record the test machine with each result. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Give services the standard `ClaimsPrincipal` | Services would read provider claims, against FR-010 |
| Mapping by code plug-in | NFR-007 asks for configuration changes only |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| No application caller can be classified before OQ-05 | Failure | Refuse unclassified tokens (DP-21) | R-06 |
| An ID token with roles is taken for an application token | Security | Positive application marker in each profile (SPEC-AUTH-003 section 14) | R-06 |
