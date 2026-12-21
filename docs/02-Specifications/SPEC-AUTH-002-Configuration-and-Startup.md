# SPEC-AUTH-002 Configuration, registration and start-up guards

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-002

## 2. Feature Name

Configuration, registration and start-up guards

## 3. Purpose

Give a service two calls that switch on authentication and authorization, and refuse to start when the configuration is unsafe.

## 4. Business Context

A wrongly configured issuer in production could let test accounts in. Many teams will use the SDK without IAM knowledge, so setup must be short and mistakes must be found at start-up.

## 5. Scope

### In scope

- `AddUdpAuth` and `UseUdpAuth`, and the core registration for workers.
- Binding and validating the `Auth.*` settings of SRS 14.2.
- Environment guard for issuers and for the test issuer.
- Behaviour in disaster recovery.

Under the interim rule of OQ-39, a BFF host does not call `AddUdpAuth` or `UseUdpAuth`. It may use `AddUdpAuthCore` for workload calls only.

### Out of scope

- The Configuration SDK and the configuration service.
- The meaning of settings owned by other specifications. Those specifications define it.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-006 | Must | The SDK shall be added to an ASP.NET Core service with one registration call for services and one for middleware, consistent with the other UDP SDKs. |
| SDK-AUTH-FR-007 | Must | The SDK shall hold the trusted issuer set per environment and shall refuse to start when an issuer marked non-production (DEV or TEST) is configured in UAT, PROD or DR. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-009 | Must | The SDK shall have no regional dependency of its own: in DR (UAE Central) it uses the same issuers as PROD and reads its settings from the configuration replica. |
| SDK-AUTH-SEC-003 | Must | The test issuer shall be impossible to activate in UAT, PROD and DR: the service shall refuse to start if test issuer configuration is present in those environments. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Service registration | Registers all SDK services; each call is safe to repeat |
| Middleware registration | Adds authentication, then authorization, in the required order |
| Options model | Typed view of `Auth.*` with the SRS defaults |
| Options validator | Checks every rule below and reports all errors together |
| Environment guard | Compares issuer class and test issuer with the current environment |
| Telemetry facade | The only place where SDK code logs, counts or starts spans. It is part of the foundation, because all specifications use it. SPEC-AUTH-014 defines the events |

## 9. Architecture Interactions

1. The host loads configuration, normally through the Configuration SDK.
2. `AddUdpAuth(configuration)` binds the `Auth` section and registers services.
3. At host start the validator and guard run before the service accepts traffic.
4. `UseUdpAuth()` adds the middleware.

The workload credential is created before `Auth.*` is read, because the Configuration SDK may need it (DP-16).

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `AddUdpAuth(configuration)` | AspNetCore | Registers everything a web service needs. Returns the service collection |
| `UseUdpAuth()` | AspNetCore | Adds the middleware. Fails if `AddUdpAuth` was not called |
| `AddUdpAuthCore(configuration)` | Core | Registers outbound identity and actor context for hosts without HTTP (DP-04) |

Names are indicative in the SRS (OQ-01).

## 11. Data Contracts

Settings and defaults from SRS 14.2:

| Setting | Default | Used by |
|---|---|---|
| `Auth.Issuers[]` | None (required) | 003, 004; guard here |
| `Auth.ClaimsMapping.<profile>` | Entra profile | 004 |
| `Auth.ClockSkewMinutes` | 5 | 003 |
| `Auth.AllowedAlgorithms` | RS256 | 003 |
| `Auth.Keys.MaxCacheHours` | 24 | 003 |
| `Auth.Assurance.MinimumByPermission` | Empty | 007 |
| `Auth.Outbound.<client>.Mode` | OnBehalfOf in user context, otherwise Workload. For a client marked External: no UDP token (DP-13) | 012 |
| `Auth.Outbound.<client>.Audience` | None | 012 |
| `Auth.Outbound.<client>.External` | false | 012 |
| `Auth.Delegation.Enabled` | true | 008 |
| `Auth.Delegation.HeaderName` | X-UDP-Acting-For | 008 |
| `Auth.Delegation.ResolverAddress` | None (required if enabled) | 008 |
| `Auth.Delegation.CacheSeconds` | 60 | 008 |
| `Auth.AssertedUser.TrustedClients` | Empty | 010 |
| `Auth.Revocation.Enabled` | true | 011 |
| `Auth.Revocation.MaxLagSeconds` | 300 | 011 |
| `Auth.Resilience.Policy` | Platform default | 013 |
| `Auth.Performance.P95Ms` | 2 | Performance test only (003) |
| `Auth.Logging.SuccessEvents` | Off in PROD. Other environments: off unless set (OQ-24) | 014 |
| `Auth.TestIssuer` | DEV and TEST only. Same fields as an issuer entry, without metadata address, which the test kit supplies | 015; guard here |

The test kit issuer always has the reserved name `udp-test-issuer` (DP-22, proposal).

An issuer entry has: name, metadata address, audiences, identity pool, claims mapping profile and environment class.
How dotted names map to configuration keys depends on the Configuration SDK (OQ-02).

## 12. Security Requirements

- Non-production issuers and the test issuer are refused in UAT, PROD and DR.
- An unknown or missing environment name is treated as protected (DP-07).
- The SDK reads no secrets. Validation messages name the setting, never a sensitive value.

## 13. Authorization Requirements

Not applicable. This specification only wires the parts that decide.

## 14. Validation Rules

| Rule | Result |
|---|---|
| No issuer configured | Start-up fails |
| Issuer without name, metadata address, audience, pool, profile or environment class | Start-up fails |
| Two issuers with the same name or metadata address | Start-up fails |
| Metadata address not HTTPS | Start-up fails (SEC-004) |
| Unknown claims mapping profile | Start-up fails |
| Non-production issuer in a protected environment | Start-up fails (VE-013) |
| Any `Auth.TestIssuer` content in a protected environment | Start-up fails (VE-012) |
| Reserved test issuer name in `Auth.Issuers[]`, any environment | Start-up fails (DP-22) |
| Delegation enabled without resolver address | Start-up fails |
| A time value of 0 or less. Exceptions: `ClockSkewMinutes` = 0, and `Delegation.CacheSeconds` = 0, which switches the cache off | Start-up fails |
| Unknown assurance level name or outbound mode | Start-up fails |

Rules for outbound clients, permission names and PublicRead are in 012, 007 and 006. They use the same validator, so one start shows all errors.

## 15. Error Handling

Start-up failure raises one configuration exception. It lists every broken rule with the setting name. Unreachable metadata is not a configuration error and does not make start-up fail (DP-06).

## 16. Edge Cases

- `UseUdpAuth` is called twice: the second call has no effect. The SDK does not check the order against routing (DP-29).
- The environment name differs only in letter case. Compare without case.
- DR runs with production issuers and is a protected environment.
- `Auth.TestIssuer` exists but is empty. Treat any present section as configuration.

## 17. Dependencies

- Needs: [SPEC-AUTH-001](SPEC-AUTH-001-Solution-Packaging-and-Release.md)
- Needed by: [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md), [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-010](SPEC-AUTH-010-Asserted-End-User.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md), [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md)
- External: DEP-06

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-002-01 | SDK-AUTH-FR-006 | A new service is protected with `AddUdpAuth` and `UseUdpAuth` only. |
| AC-002-02 | SDK-AUTH-FR-007 | A service in PROD, UAT or DR with an issuer marked DEV or TEST fails at start-up and names the issuer. |
| AC-002-03 | SDK-AUTH-FR-007 | The same issuer is accepted in DEV and TEST. |
| AC-002-04 | SDK-AUTH-SEC-003 | A service in UAT, PROD or DR with any `Auth.TestIssuer` content fails at start-up. |
| AC-002-05 | SDK-AUTH-SEC-003 | A service with an unknown environment name applies the protected rules. |
| AC-002-06 | SDK-AUTH-NFR-009 | With DR configuration from the replica, the service starts with production issuers and no setting names a region. |

## 19. Unit Testing Scenarios

- Defaults equal SRS 14.2 for every optional setting.
- Each validation rule has one passing and one failing case.
- Several broken rules are reported in one exception.

## 20. Integration Testing Scenarios

- The reference service starts with two issuers and answers a protected call.
- A worker host starts with `AddUdpAuthCore` and no HTTP pipeline.
- The host stays up and answers 503 when metadata is unreachable at start.

## 21. Negative Testing Scenarios

- Start with the environment name misspelled and a TEST issuer.
- Call `UseUdpAuth` without `AddUdpAuth`.
- Configure an HTTP metadata address.
- Put the test kit's issuer into `Auth.Issuers[]` and mark it as production.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-006 (p. 34), SDK-AUTH-FR-007 (p. 34), SDK-AUTH-NFR-009 (p. 44), SDK-AUTH-SEC-003 (p. 45) |
| SDK share of Part A | SS-IAM-FR-008, SS-IAM-FR-053 |
| Validation and error rules | SDK-AUTH-VE-012, SDK-AUTH-VE-013 |
| Design proposals used | DP-01, DP-02, DP-04, DP-06, DP-07, DP-13, DP-14, DP-16, DP-22, DP-29 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-01 | Repository, package and type names | Before first publish | Use DP-01 names. |
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-19 | Current environment and the tenant used by UAT | Blocks FR-007 acceptance | Read the .NET host environment name. Treat an unknown name as protected (DP-07). |
| OQ-24 | Settings refreshed without restart | Before configuration freeze | Read all settings at start-up. Use the Microsoft library defaults for key refresh. Success events are off everywhere unless set. |
| OQ-39 | Use of the SDK in BFFs | Before BFFs adopt the SDK | Browser-facing BFF endpoints are not covered. A BFF host does not call AddUdpAuth or UseUdpAuth. It may use AddUdpAuthCore for workload calls only. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Log a warning for an unsafe issuer | SRS FR-007 requires refusal to start |
| Take the environment from an `Auth.*` setting | The same wrong configuration could then switch the guard off |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| UAT has no acceptable issuer until OQ-19 is answered | Failure | Decide OQ-19 in phase 0 | R-01 |
| A misspelled environment name lets test issuers in | Security | Unknown names count as protected (DP-07) | - |
