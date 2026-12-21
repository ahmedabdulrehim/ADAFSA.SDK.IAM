# SPEC-AUTH-008 Delegation (acting-for) verification

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-008

## 2. Feature Name

Delegation (acting-for) verification

## 3. Purpose

Verify on each request that a user may act for the organization or person named in the request, and for this operation.

## 4. Business Context

Company representatives sign in as themselves and act for an establishment. Who may act for whom is decided by the Empowerment & Delegation Service. The SDK makes sure no service accepts an unchecked claim.

## 5. Scope

### In scope

- Reading the acting-for header.
- The resolver interface and its default implementation.
- Scope check against the requested permission.
- Caching of positive grants and eviction on DelegationRevoked.

### Out of scope

- Storing or editing delegations.
- The resolver service.
- Exposing Actor and OnBehalfOf (SPEC-AUTH-009).
- Sending the context to other services (OQ-13).

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-040 | Must | The SDK shall accept an acting-for context sent with a request (organization or person on whose behalf the user acts; header name set by Auth.Delegation.HeaderName) and shall verify it through a pluggable delegation resolver backed by the Empowerment & Delegation Service, which returns only approved, active grants. Unverified context shall be rejected. |
| SDK-AUTH-FR-041 | Should | Positive delegation decisions may be cached through the Caching SDK for a short configurable time. Negative decisions shall not be cached. A DelegationRevoked event shall evict the cached grant. |
| SDK-AUTH-FR-044 | Must | The SDK shall pass the requested permission to the delegation resolver and allow the request only when the delegation grant covers that permission. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Header parser | Reads type and identifier of the represented party |
| `IDelegationResolver` | Asks whether a grant covers subject, party and permission |
| Default resolver | Calls `Auth.Delegation.ResolverAddress` with the workload token |
| Header check | Runs at step 9 on every endpoint, with or without a permission marker, and also when `Auth.Delegation.Enabled` is false. An unchecked context is refused (DP-12). It plugs into the policies of SPEC-AUTH-006 through `IDelegationCheck`. Health endpoints ignore the header |
| Grant cache | Stores positive grants through the Caching SDK |
| Revocation consumer | Handles DelegationRevoked |

## 9. Architecture Interactions

```mermaid
flowchart TD
  H["Acting-for header present"] --> E{"Delegation on, User caller, permission known?"}
  E -- "no" --> X["403 delegation denied"]
  E -- "yes" --> C{"Grant in cache and not revoked?"}
  C -- "yes" --> OK["Verified context"]
  C -- "no" --> R["Call resolver"]
  R -- "grant" --> S["Cache grant"] --> OK
  R -- "no grant" --> X
  R -- "timeout, error, circuit open" --> U["503 dependency unavailable"]
```

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `IDelegationResolver` | Core | One asynchronous check with cancellation. Returns a grant or no grant. Throws for technical failure |

The service can replace the default implementation.

## 11. Data Contracts

Query: SubjectId, ActingForType, ActingForId, Permission.

| Grant field | Use |
|---|---|
| ActingForType | `Establishment` or `Person` |
| ActingForId | As sent in the header |
| Permission | The checked permission |
| GrantId | Audit and revocation |
| ValidUntil | Upper limit for caching |

Cache entry (DP-11): key is SubjectId, type, ID and permission; value is GrantId and ValidUntil; lifetime is the earlier of `Auth.Delegation.CacheSeconds` and ValidUntil.
The wire format of header and resolver is open (OQ-10, OQ-11).

## 12. Security Requirements

- A context that cannot be verified is refused. The request never continues as the user alone.
- A refusal is never cached.
- Grants are cached only through the Caching SDK (FR-046).
- The resolver call uses the service's workload identity, not the user's token (DP-25; part of OQ-11).

## 13. Authorization Requirements

The user must meet the permission's other requirements as well. A grant adds a condition; it does not replace one.

## 14. Validation Rules

- Exactly one acting-for header with one value.
- Type is `Establishment` or `Person`; the identifier is not empty.
- A grant whose ValidUntil has passed counts as no grant.
- The returned party and permission must equal the query.

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| No grant, or the grant does not cover the permission | 403 `AUTH_DELEGATION_DENIED` | VE-007 |
| Header malformed or repeated | 403 `AUTH_DELEGATION_DENIED` | FR-040 |
| Context cannot be checked (DP-12) | 403 `AUTH_DELEGATION_DENIED` | FR-040; OQ-12 |
| Resolver unavailable or circuit open | 503 `AUTH_DEPENDENCY_UNAVAILABLE` | VE-008 |
| No workload token for the resolver call, or the call times out | 503 `AUTH_DEPENDENCY_UNAVAILABLE`, never 403 | VE-008 |

## 16. Edge Cases

- The shared cache is down: ask the resolver directly. The concurrency limit of the resolver pipeline protects the resolver (SPEC-AUTH-013, value from OQ-25).
- DelegationRevoked arrives while a check is running: the revoked-grant marker stops the new cache entry from being used. The marker is keyed by GrantId and lives at least `Auth.Delegation.CacheSeconds` plus the longest resolver call with retries. A DelegationRevoked message is completed only after the marker write succeeded.
- A permission requires a delegation context but no header was sent: 403 `AUTH_DELEGATION_DENIED`.
- The user acts for themself as Person: ask the resolver as usual.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md)
- Needed by: [SPEC-AUTH-009](SPEC-AUTH-009-Actor-Context.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md)
- External: DEP-03, DEP-05, DEP-08, DEP-11

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-008-01 | SDK-AUTH-FR-040 | A request acting for an establishment the user is not empowered for is rejected with 403 `AUTH_DELEGATION_DENIED`. |
| AC-008-02 | SDK-AUTH-FR-040 | With the resolver unavailable, the request gets 503 and never continues without delegation. |
| AC-008-03 | SDK-AUTH-FR-041 | After a DelegationRevoked event, the next request is checked against the resolver. |
| AC-008-04 | SDK-AUTH-FR-041 | A refused check is asked again on the next request. |
| AC-008-05 | SDK-AUTH-FR-041 | No grant is used after its ValidUntil. |
| AC-008-06 | SDK-AUTH-FR-044 | A delegate allowed to view but not to submit is rejected with 403 on submit. |

## 19. Unit Testing Scenarios

- Header parser with valid, empty, repeated and unknown values.
- Cache lifetime rule and key uniqueness per permission.
- Revoked-grant marker.

## 20. Integration Testing Scenarios

- Grant, refusal, outage and recovery with a fake resolver.
- Cache down and many requests in parallel: resolver calls stay within the concurrency limit.
- Revocation event between two requests.

## 21. Negative Testing Scenarios

- A grant for another party or permission is returned by the resolver.
- A Service caller sends the header.
- Delegation is switched off and the header is present.
- The header is sent to an unmarked and to a PublicRead endpoint.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-040 (p. 41), SDK-AUTH-FR-041 (p. 41), SDK-AUTH-FR-044 (p. 42) |
| SDK share of Part A | SS-IAM-FR-040 |
| Validation and error rules | SDK-AUTH-VE-007, SDK-AUTH-VE-008 |
| Design proposals used | DP-11, DP-12, DP-25 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-10 | Format of the acting-for header | Blocks FR-040 | Parser behind an internal interface. |
| OQ-11 | Delegation resolver contract | Blocks FR-040, FR-041 and FR-044 | Use Assumption 6: one check per (subject, acting-for, permission) returning grant and expiry. |
| OQ-12 | Acting-for context that cannot be checked | Before FR-040 acceptance | Reject with 403 AUTH_DELEGATION_DENIED (DP-12). |
| OQ-13 | Acting-for context on downstream calls | Before FR-032 acceptance | Do not propagate it. Log a warning when a delegated request makes a call in user context. |
| OQ-25 | Resilience values | Blocks FR-035 acceptance | Make the policy name and values configurable; ship no invented defaults. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Put the represented party in the token | Excluded by SS-IAM-FR-040 |
| Ignore an unverified header and continue | FR-040 requires refusal |
| Delete cached grants by key search | Slow and open to a race |
| Share one resolver call between equal requests | Adds concurrency code before resolver load is known. Revisit if load tests show overload |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| The Delegation Service has no SRS yet | Failure | Interface and fake resolver; the default resolver waits for OQ-11 | R-01 |
| The resolver is overloaded when the cache is down | Scalability | Concurrency limit in the resolver pipeline (OQ-25) | - |
