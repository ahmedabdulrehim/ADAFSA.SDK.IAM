# Specifications Index

15 specifications cover the 63 SDK requirements of SRS-SS-IAMAUTH v1.2 (14.12.2026). Each requirement has one owner.

"Blocked by" lists the questions whose level starts with "Blocks". The coverage matrix also lists questions that must be answered before acceptance ("accept after"). Work can be merged with the interim rules, but not accepted.

OQ-24, OQ-31 and OQ-33 apply to all specifications and are not repeated in each section 23. Goals are in section 3 and non-goals in section 5 (Out of scope) of each specification, as the feature-spec standard asks. Other ID families: DEP in [Dependencies-Analysis](../01-Requirements-Analysis/Dependencies-Analysis.md), DR, DEV and VE in the [Requirements-Register](../01-Requirements-Analysis/Requirements-Register.md).

| ID | Name | Owned requirements | Acceptance criteria | Blocked by |
|---|---|---|---|---|
| [SPEC-AUTH-001](SPEC-AUTH-001-Solution-Packaging-and-Release.md) | Solution, packaging and release | 4 | 7 | OQ-03, OQ-22 |
| [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md) | Configuration, registration and start-up guards | 4 | 6 | OQ-02, OQ-19 |
| [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md) | Token validation and signing keys | 8 | 12 | OQ-03, OQ-05, OQ-19, OQ-32 |
| [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md) | UDP principal and claims mapping | 9 | 10 | OQ-05, OQ-09, OQ-14, OQ-32 |
| [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md) | Error responses | 3 | 5 | OQ-03 |
| [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md) | Endpoint protection and PublicRead | 3 | 6 | OQ-05, OQ-06 |
| [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md) | Permission-based authorization and step-up | 6 | 8 | OQ-04, OQ-05 |
| [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md) | Delegation (acting-for) verification | 3 | 6 | OQ-02, OQ-10, OQ-11 |
| [SPEC-AUTH-009](SPEC-AUTH-009-Actor-Context.md) | Actor context for audit and messages | 3 | 5 | OQ-02, OQ-05, OQ-29 |
| [SPEC-AUTH-010](SPEC-AUTH-010-Asserted-End-User.md) | Asserted end-user from TAMM | 1 | 4 | OQ-09 |
| [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md) | Token rejection after revocation events | 1 | 6 | OQ-02, OQ-14, OQ-15, OQ-16, OQ-37 |
| [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md) | Outbound identity | 6 | 7 | OQ-02, OQ-03, OQ-35 |
| [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md) | Resilience, caching rules and concurrency | 3 | 5 | OQ-25 |
| [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md) | Observability | 7 | 8 | OQ-02, OQ-03 |
| [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md) | Test kit, conformance and developer guide | 2 | 3 | None |

## Terms

| Term | Meaning in these documents |
|---|---|
| ADAFSA | The organization that owns the platform and this SDK |
| UDP | The ADAFSA platform described by the SRS. Its backend services use this SDK |
| BFF | Backend for a frontend: the server part of a web portal. It keeps tokens on the server (SS-IAM-FR-080) |
| TAMM | A government service channel. It is not an identity provider for UDP (DR-06) |
| UAE PASS | The national digital identity, used by customers to sign in (DR-05) |
| DGE | The government entity that manages the staff (ADGov) tenant |
| Channel client | An application registration of a UDP channel that calls PublicRead endpoints without an end-user. How it is recognised is open (OQ-05) |
| OMH SLO | The process of the OMH strategy (SRS reference REF-06) that sets service level objectives and alert thresholds |
| Interim rule | The answer used until an open question is decided. Work can be merged with it, but not accepted |
| Protected environment | UAT, PROD, DR, or any environment name the SDK does not recognise (DP-07). Only DEV and TEST are open |
| Principal type | User, Service or ExternalSystem (SPEC-AUTH-004) |
| Application caller | A Service or ExternalSystem principal |
| Assurance level | How strongly a user signed in: Basic, Verified or High |
| Step-up | Response 401 `AUTH_STEP_UP_REQUIRED` that asks the user to sign in again at a higher level (FR-028) |
| PublicRead | Marker for a read-only endpoint that a channel client may call without an end-user (FR-005) |
| Acting-for context | The organization or person a user acts for, sent in the acting-for header and verified per request (SPEC-AUTH-008) |
| Workload token | A token of the calling service itself, from AKS Workload Identity |
| On-behalf-of, Forward | Outbound modes that carry the user's identity: a new token for the next audience, or the user's own token (SPEC-AUTH-012) |
| Reason category | Internal cause of a refusal, for logs and metrics only (SPEC-AUTH-003 section 11) |
| Start-up fails | The host stops before it accepts traffic and reports all broken rules (SPEC-AUTH-002 section 15) |

## Reading order

1. 002 Configuration and 003 Token validation: how a request gets in.
2. 004 Principal and 007 Authorization: who the caller is and what is allowed. The decision order in 007 applies to all.
3. 005 Errors: how a refusal looks.
4. The others in any order.
