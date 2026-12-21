# Requirements Analysis

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Method: EGM zoom-out first, then zoom-in on each requirement.

## 1. Result

| Disposition | Part A (service) | Part B (SDK) | Total |
|---|---|---|---|
| Implemented by this SDK | 0 | 55 | 55 |
| Partially implemented by this SDK | 19 | 6 | 25 |
| Implemented externally | 42 | 0 | 42 |
| Out of scope | 0 | 0 | 0 |
| Requires clarification | 0 | 2 | 2 |
| **Total** | 61 | 63 | 124 |

The 19 "partially implemented" items of Part A are service requirements whose text, details or acceptance criteria also ask something of the SDK.
No numbered requirement is out of scope. The ten out-of-scope topics of SRS chapter 5 are in the [Out-of-Scope-Register.md](Out-of-Scope-Register.md).

Main points:

1. **Scope.** The SDK is Part B of the SRS. Part A is a configured Microsoft identity platform plus deployed services (assumption WA-01, to be confirmed). The 42 externally implemented requirements have no delivery baseline here.
2. **The security core can start now for user tokens.** Token validation, principal mapping, permissions and error handling depend mostly on the SRS itself. Application callers wait for OQ-05.
3. **Four areas wait for other teams:** delegation resolver, revocation events, message envelope and TAMM assertion.
4. **The SRS contradicts itself on one security outcome:** 403 or 401 for an administrator with too low an assurance level (OQ-04).
5. **The SRS does not say how to tell a UDP service, an external system and a channel client apart** (OQ-05). FR-004, FR-005, FR-012, FR-021 and FR-043 need that rule.
6. **The SRS wants signed packages; the template ships unsigned ones** (OQ-22). This blocks production release, not development.

## 2. Zoom-out

### What the SDK is for

Every UDP backend service must decide who is calling and what the caller may do. The SDK gives all services one way to do that.
It validates the token, builds a principal that does not depend on the identity product, and applies the permissions that the service declares.
It also obtains tokens for the service's own calls.

### Boundary

The SDK runs inside each service. It stores nothing permanently, issues no tokens, holds no business rules and offers no user interface.
Details and diagrams are in [Architecture-Analysis.md](Architecture-Analysis.md).

### How the requirements relate

- **Validation** (FR-001 to 004) feeds the **principal** (FR-010 to 017). Everything else reads the principal.
- **Authorization** (FR-020 to 028) combines principal, declared permission and settings.
- **Delegation** (FR-040 to 046) adds a represented party, but never changes the subject.
- **Revocation** (FR-008) can cancel a token that is otherwise valid.
- **Errors** (FR-050 to 052) are the only way a refusal leaves the service.
- **Outbound identity** (FR-030 to 036) reuses the validated user token or the workload identity.

## 3. Zoom-in: Part B, Auth SDK

"Implication" states what the requirement means for the build. "Verified by" states how it can be tested.

### Token validation and start-up

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-001 | Validate every access token | Implemented | Configure the Microsoft JwtBearer stack per issuer. The SDK supplies settings and adds no parsing or cryptography. | Integration test with tampered, wrong-issuer, wrong-audience and expired tokens | OQ-03 |
| SDK-AUTH-FR-002 | Signing key discovery and rollover | Implemented | One metadata and key cache per issuer. Refresh on a schedule and, rate limited, on an unknown key identifier. | Integration test that rolls the test issuer key | OQ-30 |
| SDK-AUTH-FR-003 | Several trusted issuers | Implemented | Issuers come only from `Auth.Issuers[]`. Keys and audiences of one issuer must not be usable for another. | Integration test with two trusted issuers and one untrusted issuer | OQ-19 |
| SDK-AUTH-FR-004 | Access tokens only | Implemented | The stack must tell access tokens from ID tokens even when the audience matches. | Negative test with an ID token whose audience equals the API audience | OQ-05 |
| SDK-AUTH-FR-005 | Protected by default | Implemented | A fallback policy protects every unmarked endpoint. PublicRead endpoints are listed and checked at start-up. | Integration and start-up tests | OQ-05, OQ-06, OQ-07, OQ-08, OQ-39 |
| SDK-AUTH-FR-006 | One-line registration | Implemented | Two entry points hide all wiring. | Reference service compiled with the two calls only | OQ-01, OQ-02 |
| SDK-AUTH-FR-007 | Environment issuer guard | Implemented | A start-up validator compares issuer environment class with the current environment. | Start-up test per environment value | OQ-19 |
| SDK-AUTH-FR-008 | Reject tokens issued before a revocation event | Implemented | Event consumer writes revocation times; a per-request check compares them with `iat`. | Integration test with a role-change event and a timed check | OQ-02, OQ-14, OQ-15, OQ-16, OQ-37 |

### UDP principal

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-010 | Map to the UDP principal | Implemented | A mapper driven by the issuer's profile builds an immutable principal. | Unit tests per profile; code scan of the reference service | OQ-17, OQ-18 |
| SDK-AUTH-FR-011 | Principal accessor | Implemented | The accessor must flow across asynchronous work started by the request. | Integration test with a background task | - |
| SDK-AUTH-FR-012 | Principal type | Requires clarification | User is derived from delegated scope. The rule that separates Service from ExternalSystem is missing in the SRS. | Unit tests once the rule is decided | OQ-05 |
| SDK-AUTH-FR-013 | Stable identity key | Implemented | SubjectId combines issuer and immutable subject. No decision code may read e-mail, UPN, phone or display name. | Unit test; code review | OQ-14 |
| SDK-AUTH-FR-014 | Identity tenant | Implemented | Separate IdentityTenantId field. | Unit test with two issuers | - |
| SDK-AUTH-FR-015 | Asserted end-user from TAMM | Requires clarification | The SRS does not say how the assertion travels or is protected. Only the trust gate and the mapped model can be designed now. | Integration tests after OQ-09 | OQ-09, OQ-27, OQ-28 |
| SDK-AUTH-FR-016 | No business tenant from tokens | Implemented | The principal type has no business-tenant member. | API snapshot review | - |
| SDK-AUTH-FR-017 | Organizational unit | Implemented | Map `orgUnit` for workforce users only. | Unit tests for both pools | OQ-17 |

### Authorization

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-020 | Permission-based policies | Implemented | Permission registry plus one ASP.NET Core policy per permission. | Integration test for 403 | - |
| SDK-AUTH-FR-021 | Standard requirement types | Implemented | Seven requirement types with fixed semantics. | Unit tests per type | OQ-05, OQ-17, OQ-26, OQ-27 |
| SDK-AUTH-FR-022 | Resource-level extension point | Implemented | A typed handler interface receives principal and resource. | Unit and integration test with a sample handler | - |
| SDK-AUTH-FR-023 | Enforce at the boundary | Implemented | No code path skips evaluation because of upstream checks. | Integration test calling the service directly | - |
| SDK-AUTH-FR-024 | No trust from network location | Implemented | No allow-list by address, host or mesh header. | Integration test of an internal call without token | - |
| SDK-AUTH-FR-025 | Privileged access | Implemented | Combines admin role and minimum assurance. Its 403 result conflicts with FR-028 for users. | Integration test; expected code depends on OQ-04 | OQ-04, OQ-17 |
| SDK-AUTH-FR-026 | Never trust identity headers | Implemented | Mapper input is the validated token only. | Negative test with identity headers | OQ-09 |
| SDK-AUTH-FR-027 | Access decisions in-process | Implemented | No Rule Decision Engine dependency in any package. | Dependency inspection; integration test | - |
| SDK-AUTH-FR-028 | Step-up for insufficient assurance | Implemented | A failed assurance check for a User becomes a 401 challenge with RFC 9470 parameters. | Integration test of header and body | OQ-04, OQ-17, OQ-26, OQ-27 |

### Outbound identity

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-030 | Workload identity for own calls | Implemented | MSAL client credentials with a federated assertion from AKS. | Integration test against a real or emulated token endpoint | OQ-35 |
| SDK-AUTH-FR-031 | One workload credential | Partially implemented | The SDK supplies the credential. The other SDKs must accept it. | Integration test with the Messaging SDK | OQ-02, OQ-35 |
| SDK-AUTH-FR-032 | Outbound handler per client | Implemented | A delegating handler picks workload, on-behalf-of or forward mode per named client. | Integration tests per mode | OQ-13, OQ-20, OQ-21, OQ-35, OQ-39 |
| SDK-AUTH-FR-033 | Propagate trace context | Implemented | Standard .NET propagation carries W3C trace context; the handler adds the correlation identifier. | Integration test of downstream headers | OQ-03 |
| SDK-AUTH-FR-034 | No user tokens outside UDP | Implemented | A start-up validator rejects Forward for External clients. | Start-up test | OQ-20 |
| SDK-AUTH-FR-035 | Resilient dependency calls | Implemented | One resilience pipeline per dependency. | Fault-injection tests | OQ-25 |
| SDK-AUTH-FR-036 | User information only via IAM APIs | Implemented | No Graph package in the dependency graph, direct or transitive. | Lock-file check in CI | - |

### Delegation and actor context

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-040 | Verify acting-for context | Implemented | Parse the header, call the resolver and fail closed. | Integration tests with a fake resolver | OQ-10, OQ-11, OQ-12 |
| SDK-AUTH-FR-041 | Cache positive delegation decisions | Implemented | Cache positive grants only; a revocation event must defeat the cached grant. | Integration test with a revocation event | OQ-02, OQ-11 |
| SDK-AUTH-FR-042 | Actor and represented party | Implemented | Actor and OnBehalfOf on the principal; CustomerContext derived from the verified context. | Unit tests and a log check | OQ-28 |
| SDK-AUTH-FR-043 | Actor context for the Audit Trail SDK | Implemented | `IActorContextProvider` maps the principal to audit actor types. | Unit tests of the mapping table | OQ-02, OQ-05, OQ-28 |
| SDK-AUTH-FR-044 | Delegation scope covers the permission | Implemented | The requested permission is part of the resolver query and of the cache key. | Integration test: view allowed, submit denied | OQ-11, OQ-12 |
| SDK-AUTH-FR-045 | Actor context for message consumers | Partially implemented | Rebuild the actor context from envelope identifiers. The producer side depends on the Messaging SDK. | Integration test with a message | OQ-02, OQ-29 |
| SDK-AUTH-FR-046 | What is cached where | Implemented | Keys and tokens stay in the Microsoft in-process caches. | Inspect shared cache content after a test run | - |

### Error responses

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-050 | Generic 401 | Implemented | One writer for every 401, so that bodies cannot differ. | Compare bodies of expired and forged tokens | OQ-03 |
| SDK-AUTH-FR-051 | Generic 403 | Implemented | One writer for 403, with two codes and no detail. | Body inspection | OQ-03 |
| SDK-AUTH-FR-052 | Fail closed with 503 | Implemented | Dependency failures must be kept apart from invalid tokens inside the authentication handler. | Integration test with the issuer unreachable | OQ-03, OQ-30 |

### Telemetry

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-060 | Security log events | Implemented | One structured record per 401 and 403. | Log assertions | OQ-02 |
| SDK-AUTH-FR-061 | Metrics | Implemented | Counters and histograms with bounded labels. | Metric assertions; check in Azure Monitor | OQ-02 |
| SDK-AUTH-FR-062 | Health contribution | Implemented | The health check reads key-cache state. | Fault injection with a test clock | OQ-23 |

### Testing

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-FR-070 | Test kit | Implemented | Separate package with a test issuer and builders. | Unit test for each principal type | OQ-36 |

### Non-functional

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-NFR-001 | Performance | Implemented | Keep the per-request path free of network calls. | Performance test | OQ-32 |
| SDK-AUTH-NFR-002 | Performance | Implemented | Rely on the MSAL cache and near-expiry renewal. | Count token calls under load | - |
| SDK-AUTH-NFR-003 | Availability | Implemented | Last known good keys stay valid for the configured age. | Test with a controlled clock | - |
| SDK-AUTH-NFR-004 | Reliability | Implemented | No blocking waits; shared state uses thread-safe types. | Banned-symbol rule; concurrency test | - |
| SDK-AUTH-NFR-005 | Compatibility | Implemented | `net10.0` target; both endpoint styles supported. | Build; tests on both styles | - |
| SDK-AUTH-NFR-006 | Maintainability | Implemented | Version base and API snapshots from the template. | Pipeline evidence | OQ-03, OQ-22 |
| SDK-AUTH-NFR-007 | Portability | Implemented | All provider names live in the mapping profile. Outbound token calls also depend on the provider: authority, federated assertion and on-behalf-of support. | Conformance suite on a second issuer | OQ-32 |
| SDK-AUTH-NFR-008 | Usability | Implemented | Developer guide with examples per requirement type and outbound mode. | Walk-through by a developer who does not know IAM | - |
| SDK-AUTH-NFR-009 | Disaster recovery | Partially implemented | No region name or regional address in the SDK. The replica itself is external. | Configuration test; DR rehearsal | - |

### Security

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-SEC-001 | Security | Implemented | Dependencies limited to the named Microsoft libraries for token work. | Dependency and code review | - |
| SDK-AUTH-SEC-002 | Security | Implemented | Redaction by design: no API accepts a raw token for logging. | Scan captured telemetry for test tokens | - |
| SDK-AUTH-SEC-003 | Security | Implemented | Start-up guard rejects any `Auth.TestIssuer` content in protected environments. | Start-up test per environment | OQ-19 |
| SDK-AUTH-SEC-004 | Security | Partially implemented | Reject non-HTTPS metadata addresses. The outbound path itself is platform networking. | Start-up test | - |
| SDK-AUTH-SEC-005 | Security | Partially implemented | NuGet audit in restore plus the template Scan stage. | Pipeline evidence | - |

### Observability

| Requirement | Title | Disposition | Implication | Verified by | Open |
|---|---|---|---|---|---|
| SDK-AUTH-OBS-001 | Observability | Implemented | Activities for each authentication and authorization step. | Trace assertions | OQ-02 |
| SDK-AUTH-OBS-002 | Observability | Implemented | One correlation source for response, log and trace. | Compare the three values | OQ-03 |
| SDK-AUTH-OBS-003 | Observability | Partially implemented | The SDK emits the signals and documents the rules. Deploying alerts and setting thresholds is an operations task. | Review of rule definitions | OQ-34 |

## 4. Zoom-in: Part A, Identity & Access Service

"Responsible" is derived from the SRS text. The SRS does not name a team for every item.

| Requirement | Title | Disposition | Responsible | Reason | Related SDK requirement |
|---|---|---|---|---|---|
| SS-IAM-FR-001 | Workforce identity pool | Implemented externally | DGE; ADAFSA IAM | Tenant configuration in ADGov. No SDK behaviour. | SDK-AUTH-FR-003 |
| SS-IAM-FR-002 | Customer identity pool | Implemented externally | ADAFSA IAM | External ID tenant and user flows. | SDK-AUTH-FR-003 |
| SS-IAM-FR-003 | UAE PASS federation | Implemented externally | ADAFSA IAM; UAE PASS | Federation set up in External ID. The SDK reads the resulting claims. | SDK-AUTH-FR-010 |
| SS-IAM-FR-004 | Further identity providers | Implemented externally | ADAFSA IAM | Federation set up in the identity platform. | SDK-AUTH-NFR-007 |
| SS-IAM-FR-005 | External system clients | Partially implemented | ADAFSA IAM | Registration is external. The SDK maps these clients to ExternalSystem. | SDK-AUTH-FR-012 |
| SS-IAM-FR-006 | Workload identity per service | Partially implemented | Platform team | Identities and federation are external. The SDK uses them for outbound calls. | SDK-AUTH-FR-030, SDK-AUTH-FR-031 |
| SS-IAM-FR-007 | Alternative sign-in route | Partially implemented | ADAFSA IAM; registration service | The route is external. The SDK returns the step-up response for Basic users. | SDK-AUTH-FR-028 |
| SS-IAM-FR-008 | Tenants per environment class | Partially implemented | ADAFSA IAM; DGE | Tenants are external. The SDK refuses non-production issuers in protected environments. | SDK-AUTH-FR-007 |
| SS-IAM-FR-009 | Legacy account proof and link | Implemented externally | IAM integration components; Customer MDM | Account proof and linking happen outside the SDK. | - |
| SS-IAM-FR-010 | Single token source | Partially implemented | ADAFSA IAM | IAM issues tokens. The SDK trusts only the configured IAM issuers. | SDK-AUTH-FR-003 |
| SS-IAM-FR-011 | Supported flows | Implemented externally | ADAFSA IAM; channels | Flows are enabled in the tenants. The SDK uses two of them outbound. | SDK-AUTH-FR-030, SDK-AUTH-FR-032 |
| SS-IAM-FR-012 | API resources, scopes and audiences | Partially implemented | ADAFSA IAM; service teams | Registration is external. The SDK rejects other audiences and obtains on-behalf-of tokens. | SDK-AUTH-FR-001, SDK-AUTH-FR-032 |
| SS-IAM-FR-013 | Token lifetimes | Partially implemented | ADAFSA IAM | Lifetimes are tenant settings. The SDK rejects expired tokens. | SDK-AUTH-FR-001 |
| SS-IAM-FR-014 | Signing key rollover | Partially implemented | Identity platform | Rotation is external. The SDK follows it without restart. | SDK-AUTH-FR-002 |
| SS-IAM-FR-015 | Claims for the UDP principal | Implemented externally | ADAFSA IAM | Token content is configured in the tenants. | SDK-AUTH-FR-010 |
| SS-IAM-FR-016 | Assurance level claim | Partially implemented | ADAFSA IAM | IAM issues the claim. The SDK reads it and treats missing or unknown as Basic. | SDK-AUTH-FR-010, SDK-AUTH-FR-021 |
| SS-IAM-FR-017 | Claims enrichment | Implemented externally | IAM integration components | Service endpoint called by the identity platform. | - |
| SS-IAM-FR-020 | Roles and scopes as code | Implemented externally | Service teams; ADAFSA IAM; DGE | Configuration as code and request pack. | SDK-AUTH-FR-020 |
| SS-IAM-FR-021 | Group-based workforce roles | Partially implemented | DGE; ADAFSA IAM | Assignment is external. The SDK rejects older tokens within 5 minutes. | SDK-AUTH-FR-008 |
| SS-IAM-FR-022 | Roles in tokens, not groups | Implemented externally | ADAFSA IAM | Token configuration. The SDK reads roles, not groups. | SDK-AUTH-FR-010 |
| SS-IAM-FR-023 | Default customer role | Implemented externally | ADAFSA IAM | Role assigned at registration. | SDK-AUTH-FR-021 |
| SS-IAM-FR-024 | Organizational units | Implemented externally | DGE; IAM integration components | Unit hierarchy and claim are issued by IAM. | SDK-AUTH-FR-017 |
| SS-IAM-FR-030 | Just-in-time privileged roles | Implemented externally | ADAFSA IAM; DGE | Privileged Identity Management configuration. | SDK-AUTH-FR-025 |
| SS-IAM-FR-031 | Access reviews | Implemented externally | ADAFSA IAM; DGE | Review campaigns in the identity tools. | - |
| SS-IAM-FR-032 | Emergency access accounts | Implemented externally | ADAFSA IAM; DGE | Emergency accounts in the tenants. | - |
| SS-IAM-FR-040 | Acting user only | Partially implemented | ADAFSA IAM; Delegation Service | IAM issues no organization tokens. The SDK checks delegation per request. | SDK-AUTH-FR-040 |
| SS-IAM-FR-041 | TAMM as a channel | Partially implemented | ADAFSA IAM; TAMM | Registration and agreement are external. The SDK rejects TAMM tokens and handles the asserted user. | SDK-AUTH-FR-003, SDK-AUTH-FR-015 |
| SS-IAM-FR-050 | Identity profile | Implemented externally | IAM integration components | Identity Integration API endpoint. | SDK-AUTH-FR-036 |
| SS-IAM-FR-051 | Local token validation | Partially implemented | ADAFSA IAM; all consumers | The SDK is the local validator for .NET services. Having no introspection endpoint is an API matter. | SDK-AUTH-FR-001 |
| SS-IAM-FR-052 | User lookup and role administration | Implemented externally | IAM integration components | Identity Integration API endpoint. | SDK-AUTH-FR-036 |
| SS-IAM-FR-053 | Protected API | Partially implemented | IAM integration components | The API embeds the SDK. Exposure through API Management is external. | SDK-AUTH-FR-005, SDK-AUTH-FR-006 |
| SS-IAM-FR-054 | Common API rules | Implemented externally | IAM integration components | API design rule for that service. | SDK-AUTH-FR-050 |
| SS-IAM-FR-055 | Organizational-unit queries | Implemented externally | IAM integration components | Identity Integration API endpoint. | SDK-AUTH-FR-017 |
| SS-IAM-FR-056 | Identity governance connector | Implemented externally | IAM integration components; DGE | Governance connector API. | - |
| SS-IAM-FR-060 | Workforce leaver | Partially implemented | DGE; ADAFSA IAM | The leaver process is external. The SDK rejects the leaver's existing tokens after the event (Figure 6). | SDK-AUTH-FR-008 |
| SS-IAM-FR-061 | Customer self-service | Implemented externally | ADAFSA IAM; channels | Self-service flows. | - |
| SS-IAM-FR-062 | Identity lifecycle events | Implemented externally | IAM integration components | IAM publishes. The SDK only consumes two of the events. | SDK-AUTH-FR-008 |
| SS-IAM-FR-063 | Customer MDM link | Implemented externally | Customer MDM; IAM integration components | Linking between IAM and Customer MDM. | SDK-AUTH-FR-013 |
| SS-IAM-FR-064 | Audit of identity administration | Partially implemented | IAM integration components | The API writes the audit event. The SDK supplies the actor context. | SDK-AUTH-FR-043 |
| SS-IAM-FR-065 | Disable and enable customer accounts | Partially implemented | IAM integration components | The API changes the account. The SDK rejects its existing tokens. | SDK-AUTH-FR-008 |
| SS-IAM-FR-070 | Identity logs | Implemented externally | ADAFSA IAM; DGE | Log streaming from the tenants. | - |
| SS-IAM-FR-071 | Telemetry of integration components | Implemented externally | IAM integration components | Telemetry of those components. | - |
| SS-IAM-FR-072 | Identity alerts | Implemented externally | ADAFSA operations | Alert rules on identity logs. | - |
| SS-IAM-FR-080 | Web portals through the BFF | Implemented externally | BFF teams | BFF session design. | - |
| SS-IAM-FR-081 | Mobile apps | Implemented externally | Mobile teams | Mobile client design. | - |
| SS-IAM-FR-082 | Validation at entry and boundary | Partially implemented | API Management team | The gateway validates first. The SDK validates again in the service. | SDK-AUTH-FR-001, SDK-AUTH-FR-023 |
| SS-IAM-NFR-001 | Availability | Implemented externally | IAM integration components | Availability of the service. | - |
| SS-IAM-NFR-002 | Availability | Implemented externally | IAM integration components | Availability of claims enrichment. | - |
| SS-IAM-NFR-003 | Performance | Implemented externally | IAM integration components | API latency. | - |
| SS-IAM-NFR-004 | Scalability | Implemented externally | ADAFSA IAM | Tenant sizing. | - |
| SS-IAM-NFR-005 | Portability | Partially implemented | ADAFSA IAM; consumers | The SDK gives consumers the provider-neutral principal. Replacing the product is external. | SDK-AUTH-FR-010, SDK-AUTH-NFR-007 |
| SS-IAM-NFR-006 | Data residency | Implemented externally | ADAFSA; DGE; Microsoft | Data location of the tenants. | - |
| SS-IAM-NFR-007 | Localization | Implemented externally | ADAFSA IAM | Sign-in pages. | - |
| SS-IAM-SEC-001 | Security | Implemented externally | ADAFSA IAM; DGE | MFA policy. | SDK-AUTH-FR-021 |
| SS-IAM-SEC-002 | Security | Implemented externally | ADAFSA IAM; DGE | Conditional Access. | - |
| SS-IAM-SEC-003 | Security | Implemented externally | Identity platform | Password storage. | - |
| SS-IAM-SEC-004 | Security | Implemented externally | ADAFSA IAM | Attribute classification in IAM. | SDK-AUTH-SEC-002 |
| SS-IAM-SEC-005 | Security | Implemented externally | ADAFSA IAM; DGE | Tenant configuration as code. | - |
| SS-IAM-SEC-006 | Security | Implemented externally | ADAFSA IAM; service teams | Scope and role grants. | SDK-AUTH-FR-020 |
| SS-IAM-OBS-001 | Observability | Implemented externally | ADAFSA operations | Identity dashboard. | - |
| SS-IAM-OBS-002 | Observability | Implemented externally | ADAFSA operations | SLOs of the integration components. | - |

## 5. Testability

All 63 SDK requirements can be tested. Three need more than an automated test in the pipeline:

- NFR-001 needs a defined machine and load (OQ-32).
- NFR-009 needs a disaster-recovery rehearsal.
- NFR-008 needs a developer who has not used the SDK before.

Five cannot be accepted with their real counterpart until other teams deliver: FR-008, FR-015, FR-031, FR-040 and FR-045.

## 6. Requirements with the highest risk

| Requirement | Why |
|---|---|
| SDK-AUTH-FR-008 | Several teams, an undefined event identity and a five-minute limit |
| SDK-AUTH-FR-012 | The rule for principal type is missing; authorization depends on it |
| SDK-AUTH-FR-015 | No transport or integrity rule for identity data from another organization |
| SDK-AUTH-FR-032 | On-behalf-of across two tenants without settings for client registrations |
| SDK-AUTH-FR-040 | The resolver contract is owned by a service that has no SRS yet |
| SDK-AUTH-NFR-001 | 2 ms at the 95th percentile rules out any network call per request |
