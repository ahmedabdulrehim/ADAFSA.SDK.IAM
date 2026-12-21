# SPEC-AUTH-012 Outbound identity

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-012

## 2. Feature Name

Outbound identity

## 3. Purpose

Attach the right token to each outgoing call, without secrets and without leaking user tokens.

## 4. Business Context

Services call each other all the time. If each team wrote its own token code, secrets would spread and user tokens could reach outside systems.

## 5. Scope

### In scope

- Workload tokens through AKS Workload Identity.
- On-behalf-of and forwarded user tokens per named client.
- The shared credential for other SDKs and Azure clients.
- Trace context and correlation ID on outgoing calls.

### Out of scope

- Credentials of external integrations (OQ-20).
- Creating app registrations and federated credentials.
- Retry of the business call itself.
- The user token of a BFF session. This specification uses the bearer token of the inbound request only (OQ-39).

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-030 | Must | The SDK shall acquire tokens for calls made by the service itself through the OAuth 2.0 client credentials flow using AKS Workload Identity federation. Client secrets shall not be used. Tokens shall be cached until shortly before expiry. |
| SDK-AUTH-FR-031 | Should | The SDK shall provide the same workload identity credential to the other SDKs and Azure clients (Messaging, Caching, Storage, Key Vault), so a service has one identity configuration. |
| SDK-AUTH-FR-032 | Must | The SDK shall provide an outbound HTTP handler that attaches the right token per named downstream client: workload token, on-behalf-of token for the downstream audience (default in user context) or forwarded user token (only by approved setting, for calls inside one service boundary). The mode shall be set in configuration per client. |
| SDK-AUTH-FR-033 | Must | The outbound handler shall propagate the W3C trace context and correlation identifier with the call. |
| SDK-AUTH-FR-034 | Must | User tokens shall never be forwarded to systems outside the UDP platform. Calls to external systems shall use the credentials registered for that integration. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-002 | Must | Outbound tokens shall be served from cache; no request shall trigger a token call unless the cached token is missing or near expiry. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Workload credential | One credential built from the AKS Workload Identity environment |
| Token acquirer | Gets and caches tokens with MSAL, or with the part of Microsoft.Identity.Web that does not need ASP.NET Core (library knowledge, checked in US-031). Own code only closes gaps that the comparison in US-031 finds |
| Outbound handler | Picks the mode, attaches the token and propagates context |
| Client validator | Checks outbound settings at start-up |

## 9. Architecture Interactions

| Situation | Mode | Token |
|---|---|---|
| No mode set, call runs for a User | OnBehalfOf | New token for the downstream audience |
| No mode set, no User | Workload | Token of the service |
| Mode `Workload` | Workload | Token of the service |
| External client, no mode set | None | No UDP token. The integration adds its registered credential (DP-13) |
| Mode `Forward` | Forward | The caller's own token; same service boundary only |

On-behalf-of uses the tenant of the issuer that validated the inbound token, and a client ID registered for this service in that tenant (DP-15).
The credential is created before settings are read, so that the Configuration SDK can use it (DP-16).

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `AddUdpOutbound("client")` | Core | Registers a named `HttpClient` with the configured mode |
| Workload credential | Core | Exposed as the Azure SDK credential type, so that Azure clients and other SDKs accept it |
| Outbound token exception | Core | Typed. Carries client name and reason, never a token |

## 11. Data Contracts

Settings per client: `Mode` (`Workload`, `OnBehalfOf`, `Forward`), `Audience`, `External`.
There is no setting for client ID or tenant (OQ-35). Interim rule: workload tokens use the values that AKS Workload Identity provides. On-behalf-of stays blocked for any tenant whose client ID is unknown: the call fails with the typed exception and never falls back to the workload token. Until OQ-35 is answered, on-behalf-of runs only when the AKS Workload Identity client ID is the application behind the configured audience of the issuer that validated the token (client ID or App ID URI). An App ID URI can be matched without Microsoft Graph only in the form `api://<client ID>`; any other form blocks on-behalf-of until OQ-35 is answered. The SDK checks this at start-up and logs the result. Otherwise the call fails with the typed exception and the reason `obo_not_configured`.

## 12. Security Requirements

- No client secret in any setting.
- User tokens never go to a client marked External.
- Tokens are cached in process only and dropped from the request context at the end of the request (DP-18).
- Redirects must not carry the Authorization header to another host.

## 13. Authorization Requirements

The downstream service authorizes the call with its own SDK. This specification grants nothing.

## 14. Validation Rules

| Rule | Result |
|---|---|
| External client with mode Forward | Start-up fails (FR-034) |
| External client with mode OnBehalfOf | Start-up fails (DP-13) |
| UDP client (not External) without an audience | Start-up fails |
| External client with mode Workload without an audience | Start-up fails |
| Client registered in code without settings | Allowed only if an audience is set; otherwise start-up fails |

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| Token acquisition fails after bounded retries | Typed exception; the call is not sent | VE-011 |
| OnBehalfOf or Forward without a user token | Typed exception | VE-011 |
| Downstream answers 401 or 403 | Returned to the service unchanged | - |
| Downstream answers 401 to a workload token | As above. The cached token is dropped, but only the token that received the 401, only once, and at most once per client per minute (DP-25). The next call then gets a new one (role change, FR-008) | - |

## 16. Edge Cases

- Many parallel requests with an empty cache: one token call per client for workload tokens, and one per user and audience for on-behalf-of. Never one per request.
- Two users call the same client in parallel: each call carries its own user's token.
- A delegated request calls another UDP service: the context is not sent, and a warning is logged (OQ-13).
- A token near its end is renewed in the background; the old one is used until it expires (Figure 8).
- On-behalf-of is refused because the user must sign in again: typed exception with that reason.
- Background work after the request: a User principal is present but its token is gone. Acquisition fails; it never falls back to the workload token (DP-18, OQ-21).
- Memory use: the on-behalf-of cache grows with users and needs a size limit.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md)
- Needed by: [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md), [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md)
- External: DEP-07

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-012-01 | SDK-AUTH-FR-030 | A service with no secret in configuration obtains a token for a downstream API. |
| AC-012-02 | SDK-AUTH-FR-031 | The Messaging SDK authenticates to Service Bus with the credential supplied by the Auth SDK. |
| AC-012-03 | SDK-AUTH-FR-032 | A user-context client with no mode set attaches an on-behalf-of token for the downstream audience. |
| AC-012-04 | SDK-AUTH-FR-032 | Forward applies only when set explicitly. |
| AC-012-05 | SDK-AUTH-FR-033 | The downstream span shares the trace ID of the caller, and the correlation ID is sent. |
| AC-012-06 | SDK-AUTH-FR-034 | Configuring Forward for a client marked External fails at start-up. |
| AC-012-07 | SDK-AUTH-NFR-002 | One thousand calls with a valid cached token cause no token request. |

## 19. Unit Testing Scenarios

- Mode selection for each row of the table.
- Start-up rules for External clients.
- Exception content has no token.

## 20. Integration Testing Scenarios

- Two services in a chain with on-behalf-of.
- Cache renewal near expiry with a controlled clock.
- Token endpoint outage and recovery.

## 21. Negative Testing Scenarios

- Redirect from an internal to an external host.
- Anonymous call after a failed acquisition: must not happen.
- User-context call after the request has ended.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-030 (p. 39), SDK-AUTH-FR-031 (p. 39), SDK-AUTH-FR-032 (p. 40), SDK-AUTH-FR-033 (p. 40), SDK-AUTH-FR-034 (p. 40), SDK-AUTH-NFR-002 (p. 44) |
| SDK share of Part A | SS-IAM-FR-006, SS-IAM-FR-012 |
| Validation and error rules | SDK-AUTH-VE-011 |
| Design proposals used | DP-13, DP-15, DP-16, DP-18, DP-25 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-03 | Common SRS content | Blocks the error contract | Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version. |
| OQ-13 | Acting-for context on downstream calls | Before FR-032 acceptance | Do not propagate it. Log a warning when a delegated request makes a call in user context. |
| OQ-20 | Calls to external systems | Before FR-034 acceptance | No user token to an External client. With no mode, the SDK attaches nothing (DP-13). |
| OQ-21 | On-behalf-of calls from background work | Before FR-032 acceptance | Not supported; raise the typed exception (DP-18). |
| OQ-35 | Client registration used for outbound tokens | Blocks FR-030 and FR-032 | Workload tokens use the AKS Workload Identity values. On-behalf-of runs only when the AKS client ID is the application behind the configured audience of the issuer that validated the token (client ID or App ID URI). The SDK checks this at start-up and logs the result. Otherwise the call fails with the typed exception, never with the workload token. |
| OQ-39 | Use of the SDK in BFFs | Before BFFs adopt the SDK | Browser-facing BFF endpoints are not covered. A BFF host does not call AddUdpAuth or UseUdpAuth. It may use AddUdpAuthCore for workload calls only. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Own token acquisition code | DR-01 chose Microsoft.Identity.Web to avoid custom code |
| Forward the user token by default | Excluded by FR-032; each audience needs its own token |
| Client secrets in Key Vault | Forbidden for workloads by FR-030 and SS-IAM-FR-006 |
| Shared token cache | Forbidden by FR-046 |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| The workload identity cannot do on-behalf-of | Failure | Start-up check and technical proof (US-033) | R-08 |
| The on-behalf-of cache grows with users | Scalability | Size limit on the cache | - |
| A downstream that always answers 401 causes a token storm | Scalability | One refresh per token and per client interval | - |
