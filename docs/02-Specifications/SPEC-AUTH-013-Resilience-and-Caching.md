# SPEC-AUTH-013 Resilience, caching rules and concurrency

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-013

## 2. Feature Name

Resilience, caching rules and concurrency

## 3. Purpose

Set the rules for remote calls, caches and threads that all other specifications follow.

## 4. Business Context

Authentication sits in front of every request. A slow dependency must lead to a quick, clear refusal and not to a blocked service.

## 5. Scope

### In scope

- Timeouts, retries and circuit breakers for metadata, token endpoints and the delegation resolver.
- What may be cached where.
- Thread safety and non-blocking calls.

### Out of scope

- Numeric values of the platform policy (OQ-25).
- Resilience of business calls.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-035 | Must | Calls to issuer metadata, token endpoints and the delegation resolver shall use the centrally configured timeouts, bounded retries with backoff and circuit breakers. |
| SDK-AUTH-FR-046 | Must | Delegation grants shall be cached only through the Caching SDK. Signing keys and outbound tokens shall be cached in process by the Microsoft libraries and shall not be written to a shared cache. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-NFR-004 | Must | The SDK shall be thread-safe and shall not block request threads on network calls. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Resilience pipelines | One each for metadata, token endpoint and resolver, built from `Auth.Resilience.Policy`. The resolver pipeline also limits parallel calls |
| Cache adapter | The only path to the Caching SDK; typed entries only |
| Banned symbols | Forbids blocking waits in packable projects (TPL-15) |

## 9. Architecture Interactions

Specifications 003, 008 and 012 send their remote calls through these pipelines. Specifications 008 and 011 store entries through the cache adapter.

## 10. Public API Contracts

No public types.

## 11. Data Contracts

| Data | In process | Shared cache |
|---|---|---|
| Signing keys | Yes, Microsoft libraries | Never |
| Outbound tokens | Yes, MSAL | Never |
| User token of the request | Request only | Never |
| Positive grants and revoked-grant markers | No | Yes, Caching SDK |
| Revocation times and event lag | Yes, refreshed every 30 seconds | Yes, Caching SDK |

## 12. Security Requirements

- The cache adapter accepts only grants, markers, revocation times and the event lag. Nothing else can be written.
- Cache keys contain no personal data beyond SubjectId and the party identifier.
- A cache error never grants access.

## 13. Authorization Requirements

None.

## 14. Validation Rules

- A named policy must exist in configuration; otherwise start-up fails.
- Retries are bounded and wait longer each time.
- Only safe requests are retried: metadata reads, token requests and the resolver check.

## 15. Error Handling

| Dependency | After retries or with an open circuit |
|---|---|
| Issuer metadata | Cached keys if valid, otherwise 503 |
| Delegation resolver | 503 |
| Token endpoint | Typed exception |
| Shared cache, grants | Ask the resolver |
| Shared cache, revocation | Known data, health degraded (OQ-16) |

## 16. Edge Cases

- The caller cancels: stop waiting and do not count it as a failure of the dependency.
- The circuit of one issuer must not affect another issuer.
- Retries inside a library and in the pipeline must not multiply.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md)
- Needed by: [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-013-01 | SDK-AUTH-FR-035 | With the resolver timing out, the circuit opens, and requests get 503 without a resolver call while it is open. |
| AC-013-02 | SDK-AUTH-FR-035 | When the resolver recovers, the circuit closes and requests succeed without restart. |
| AC-013-03 | SDK-AUTH-FR-046 | After a full test run, the shared cache contains no token and no key. |
| AC-013-04 | SDK-AUTH-NFR-004 | A concurrency test with 1,000 parallel requests of 50 users shows no mixed principals and no thread-pool starvation. |
| AC-013-05 | SDK-AUTH-NFR-004 | The build fails when SDK code uses a blocking wait on a task. |

## 19. Unit Testing Scenarios

- Pipeline behaviour with a controlled clock: timeout, retry count, open and half-open circuit.
- Cache adapter rejects unknown entry types at compile time.

## 20. Integration Testing Scenarios

- Slow, failing and recovering resolver and metadata endpoints.
- Scan of the fake shared cache after the suite.

## 21. Negative Testing Scenarios

- Cancelled requests during a resolver call.
- One failing issuer next to a healthy one.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-035 (p. 40), SDK-AUTH-FR-046 (p. 42), SDK-AUTH-NFR-004 (p. 44) |
| SDK share of Part A | - |
| Validation and error rules | - |
| Design proposals used | DP-09, DP-11, DP-18 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-16 | Revocation event distribution, lag and cache loss | Blocks FR-008 | One consumer per service writes to the shared cache (DP-09). On cache loss continue with known data and report degraded. |
| OQ-25 | Resilience values | Blocks FR-035 acceptance | Make the policy name and values configurable; ship no invented defaults. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Fixed timeouts in code | FR-035 asks for central configuration |
| Own in-process cache for grants | FR-046 allows grants only in the Caching SDK |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Platform resilience values are missing | Failure | Interim values, named in the release notes | R-01 |
| Retries in the library and the pipeline multiply | Scalability | One retry layer per dependency | - |
