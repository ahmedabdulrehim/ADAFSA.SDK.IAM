# SPEC-AUTH-003 Token validation and signing keys

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-003

## 2. Feature Name

Token validation and signing keys

## 3. Purpose

Accept a request only when it carries a valid access token from a trusted issuer, and keep working through key changes and issuer outages up to `Auth.Keys.MaxCacheHours`.

## 4. Business Context

Each service must check tokens itself, even behind API Management. ADAFSA has separate staff and customer tenants, and both are trusted at the same time.

## 5. Scope

### In scope

- Signature, issuer, audience, lifetime and algorithm checks.
- Several trusted issuers with separate keys and audiences.
- Rejection of ID tokens and other non-access tokens.
- Discovery, caching, refresh and expiry of signing keys.
- Latency target for validation and mapping.

### Out of scope

- Revocation after events (SPEC-AUTH-011).
- Mapping claims to the principal (SPEC-AUTH-004).
- The response body (SPEC-AUTH-005).
- Network rules of the outbound path.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-001 | Must | The SDK shall validate the bearer access token of every request to a protected endpoint: signature, issuer, audience, expiry and not-before with a configurable clock skew, and the signing algorithm against an allow-list. |
| SDK-AUTH-FR-002 | Must | The SDK shall discover signing keys from the OpenID Connect metadata of each trusted issuer, cache them, and refresh them on a schedule and on an unknown key identifier (rate limited), so that key rollover needs no restart. |
| SDK-AUTH-FR-003 | Must | The SDK shall support several trusted issuers at the same time, each defined in configuration with its metadata address, accepted audiences, identity pool and claims mapping profile. Tokens from any other issuer shall be rejected. |
| SDK-AUTH-FR-004 | Must | The SDK shall accept only access tokens. ID tokens, refresh tokens and tokens issued for another audience shall be rejected. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-001 | Must | Token validation and principal mapping shall add no more than Auth.Performance.P95Ms (default 2 ms) at the 95th percentile per request, excluding the first key download; confirmed in performance tests. |
| SDK-AUTH-NFR-003 | Must | When issuer metadata is unreachable, validation shall continue with cached keys until Auth.Keys.MaxCacheHours (default 24), then fail closed. |
| SDK-AUTH-SEC-001 | Must | The SDK shall use maintained Microsoft libraries (Microsoft.Identity.Web, Microsoft.IdentityModel, MSAL) for token parsing, signature validation and token acquisition, and shall not implement its own cryptography, token parsing or token issuing. |
| SDK-AUTH-SEC-004 | Must | Issuer metadata shall be retrieved over HTTPS only, through the controlled outbound path of the platform. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Issuer scheme setup | Creates one JwtBearer scheme per issuer with its own metadata, audiences and algorithms |
| Scheme selector | Finds the issuer value with the Microsoft token handler and picks the scheme. No match means rejection |
| Access-token check | Rejects tokens that are not access tokens |
| Key loader | Loads the keys of every issuer in the background at start and repeats until it succeeds. A new instance does not wait for the first request |
| Key state tracker | Reports per issuer: not loaded, fresh, stale or expired |
| Failure classifier | Turns a validation result into a reason category or a dependency failure |

## 9. Architecture Interactions

The hook points into ASP.NET Core authentication are fixed in DP-29: mapping in the token-validated event, key state in the message-received event, 503 through the challenge, and the accessor set by the SDK middleware after authentication.

```mermaid
flowchart TD
  T["Bearer token"] --> S{"Issuer configured?"}
  S -- "no" --> U["Unauthenticated: untrusted issuer"]
  S -- "yes" --> K{"Valid keys in cache?"}
  K -- "no, metadata unreachable" --> D["Dependency unavailable"]
  K -- "yes" --> V["Microsoft validation"]
  V -- "unknown key" --> R["One rate-limited refresh, then retry"]
  R --> V2["Validate again"]
  V -- "ok" --> A{"Access token?"}
  V2 -- "ok" --> A
  V -- "fails" --> U2["Unauthenticated: reason category"]
  V2 -- "fails" --> U2
  R -- "metadata unreachable" --> D
  A -- "no" --> U2
  A -- "yes" --> P["Continue: mapping, then revocation check"]
```

Metadata calls use the resilience pipeline of SPEC-AUTH-013.

## 10. Public API Contracts

No public types. Behaviour is controlled by `Auth.Issuers[]`, `Auth.ClockSkewMinutes`, `Auth.AllowedAlgorithms` and `Auth.Keys.MaxCacheHours`.

## 11. Data Contracts

Internal validation outcome:

| Field | Values |
|---|---|
| Result | Valid, Unauthenticated, DependencyUnavailable |
| Reason category | missing, lifetime, signature, issuer, audience, algorithm, token_type, revoked, mapping, other (an exception type that has no category) |
| Issuer name | Configured name, when known |

Key states follow SRS Figure 8:

| State | Meaning | Requests |
|---|---|---|
| Not loaded | No successful download yet | 503 |
| Fresh | Last refresh succeeded | Validated |
| Stale | Refresh failed, age within `MaxCacheHours` | Validated |
| Expired | Age above `MaxCacheHours` | 503 |

## 12. Security Requirements

- Only the Microsoft libraries parse, verify or decrypt tokens (SEC-001).
- Unsigned tokens and algorithm `none` are refused, whatever the allow-list says.
- Keys of one issuer never validate a token of another issuer (DP-05).
- Metadata is read over HTTPS only (SEC-004).
- The reason category goes to logs and metrics, never to the caller.

## 13. Authorization Requirements

None. This step establishes authentication only.

## 14. Validation Rules

| Check | Rule |
|---|---|
| Header | `Authorization: Bearer` with exactly one token |
| Issuer | Equals the issuer published in the configured metadata |
| Audience | One of the issuer's configured audiences |
| Expiry and not-before | Within the clock skew, default 5 minutes |
| Algorithm | In the allow-list, default RS256 |
| Token type | Carries delegated scope, or the positive application-token marker of the profile (Entra: `idtyp` = `app`; library knowledge, OQ-05). Roles alone are not enough, because an ID token can carry roles. A token with an ID-token claim such as `nonce` is refused |
| Unknown key | One refresh, rate limited, then refusal |

## 15. Error Handling

| Condition | Outcome | Log level | SRS rule |
|---|---|---|---|
| No Authorization header | 401 | Information | VE-001 |
| Expired or not yet valid | 401 | Information, `lifetime` | VE-002 |
| Bad signature, or unknown key after one refresh | 401 | Warning, metric | VE-003 |
| Untrusted issuer, wrong audience, disallowed algorithm | 401 | Warning | VE-004 |
| ID token or other token type | 401 | Warning | VE-005 |
| Metadata unreachable, cached keys valid | Request processed, health degraded | Warning | VE-009 |
| Metadata unreachable, no valid keys | 503 | Error | VE-010 |

The SRS gives no log level for VE-001, VE-005, VE-009 and VE-010. The levels above are proposals.

## 16. Edge Cases

- A flood of tokens with random key identifiers must not cause a flood of metadata calls.
- An unknown key while metadata is unreachable: 503 as interim rule (OQ-30).
- One issuer is down and the other works: only tokens of the first issuer get 503.
- An application token without any role: the token-type check must still recognise it by its marker.
- Two Authorization headers: refuse.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md)
- Needed by: [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md), [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-003-01 | SDK-AUTH-FR-001 | A token with changed payload, wrong issuer, wrong audience or expiry beyond the skew is rejected with 401. |
| AC-003-02 | SDK-AUTH-FR-001 | An unsigned token and a token signed with an algorithm outside the allow-list are rejected with 401. |
| AC-003-03 | SDK-AUTH-FR-002 | After the issuer rolls its key, a token signed with the new key is accepted without restart. |
| AC-003-04 | SDK-AUTH-FR-002 | One hundred tokens with unknown key identifiers inside the refresh interval cause at most one metadata refresh. |
| AC-003-05 | SDK-AUTH-FR-003 | Tokens of two configured issuers are accepted in the same service; a token of an unlisted issuer is rejected with 401. |
| AC-003-06 | SDK-AUTH-FR-003 | A token that names issuer A but is signed with a key of issuer B is rejected. |
| AC-003-07 | SDK-AUTH-FR-004 | An ID token with the API audience is rejected with 401. |
| AC-003-08 | SDK-AUTH-FR-004 | An ID token that carries a `roles` claim and the API audience is rejected with 401. |
| AC-003-09 | SDK-AUTH-NFR-001 | At the 95th percentile, validation and mapping add no more than `Auth.Performance.P95Ms`, first key download excluded. |
| AC-003-10 | SDK-AUTH-NFR-003 | With metadata blocked, tokens are accepted until `Auth.Keys.MaxCacheHours`, then requests get 503. |
| AC-003-11 | SDK-AUTH-SEC-001 | The SDK source contains no own token parsing or cryptography, and token work uses only the libraries named in SEC-001. Azure Identity is used only for the shared credential type. |
| AC-003-12 | SDK-AUTH-SEC-004 | A metadata address without HTTPS makes start-up fail. |

## 19. Unit Testing Scenarios

- Failure classifier: one case per reason category.
- Key state transitions with a controlled clock.
- Scheme selection for known, unknown and missing issuer values.

## 20. Integration Testing Scenarios

- Two test issuers, key rollover, metadata outage and recovery.
- Clock skew limits: just inside and just outside.
- A new instance loads keys without any request.

## 21. Negative Testing Scenarios

- Algorithm `none`; a symmetric algorithm using the public key as secret.
- A malformed token, an empty bearer value, a very long token.
- A TAMM-issued user token (SS-IAM-FR-041).

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-001 (p. 33), SDK-AUTH-FR-002 (p. 33), SDK-AUTH-FR-003 (p. 33), SDK-AUTH-FR-004 (p. 33), SDK-AUTH-NFR-001 (p. 44), SDK-AUTH-NFR-003 (p. 44), SDK-AUTH-SEC-001 (p. 44), SDK-AUTH-SEC-004 (p. 45) |
| SDK share of Part A | SS-IAM-FR-010, SS-IAM-FR-012, SS-IAM-FR-013, SS-IAM-FR-014, SS-IAM-FR-041, SS-IAM-FR-051, SS-IAM-FR-082 |
| Validation and error rules | SDK-AUTH-VE-001, SDK-AUTH-VE-002, SDK-AUTH-VE-003, SDK-AUTH-VE-004, SDK-AUTH-VE-005, SDK-AUTH-VE-009, SDK-AUTH-VE-010 |
| Design proposals used | DP-05, DP-06, DP-29 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-03 | Common SRS content | Blocks the error contract | Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version. |
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-19 | Current environment and the tenant used by UAT | Blocks FR-007 acceptance | Read the .NET host environment name. Treat an unknown name as protected (DP-07). |
| OQ-30 | Unknown key while metadata is unreachable | Before FR-052 acceptance | 503, because validation could not be completed. The request is refused either way. |
| OQ-32 | Second issuer and performance baseline | Blocks NFR-001 acceptance | In-process second issuer with different claim names (DP-17). Record the test machine with each result. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Token introspection | Excluded by DR-03 and deviation DEV-004 |
| One scheme with merged issuers, keys and audiences | Any trusted key could then sign for any issuer |
| Trust the check made by API Management | Forbidden by FR-023 |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| The library keeps old keys for a shorter time than `Auth.Keys.MaxCacheHours` | Failure | Explicit setting and a controlled-clock test (US-011) | R-05 |
| The 2 ms target is missed | Scalability | No network call on the request path; first measurement in phase 2 | R-12 |
| A flood of unknown key IDs | Scalability | One rate-limited refresh | - |
