# SPEC-AUTH-011 Token rejection after revocation events

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-011

## 2. Feature Name

Token rejection after revocation events

## 3. Purpose

Reject tokens that were issued before a role change or an account block, so that the change works in every service within 5 minutes.

## 4. Business Context

An access token lives about an hour. Without this check, a removed administrator could keep working until the token expires.

## 5. Scope

### In scope

- Consuming RoleAssignmentChanged and IdentityDisabled.
- Storing the latest revocation time per subject.
- Comparing it with the token's `iat`.
- Detecting late events.

### Out of scope

- Publishing the events (SS-IAM-FR-062).
- Blocking sign-in.
- DelegationRevoked (SPEC-AUTH-008).
- IdentityEnabled and OrgUnitChanged. The SRS does not list them for the SDK.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-008 | Must | The SDK shall consume RoleAssignmentChanged and IdentityDisabled events through the Messaging SDK and reject with 401 any token of that subject issued before the event, so that the BFF obtains a new token and a role change or a disabled account takes effect in every service within 5 minutes. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Event consumer | Reads both events through the Messaging SDK. It applies an event to its own memory at once and completes the message only after the shared write succeeded |
| Revocation store | Latest revocation time per subject, shared through the Caching SDK. Each instance holds the recent set in memory |
| Token check | Compares `iat` with the stored time |
| Lag monitor | Each instance measures the time from the event to its use in memory, and the age of its last refresh. It also reads the time of the last successful receive, to see a stopped consumer |

## 9. Architecture Interactions

```mermaid
sequenceDiagram
  participant IAM as IAM event publisher
  participant M as Messaging SDK
  participant E as Event consumer
  participant C as Shared cache
  participant V as Token check
  IAM->>M: RoleAssignmentChanged
  M->>E: Event
  E->>C: Add entry: subject and event time
  loop Every 30 seconds, not on the request path
    V->>C: Read the recent revocation set
  end
  V->>V: Reject if iat is earlier than the stored time
```

The storage design is proposal DP-09. One instance of each service handles an event; all instances see it through the shared cache.

## 10. Public API Contracts

No public types. Settings: `Auth.Revocation.Enabled`, `Auth.Revocation.MaxLagSeconds`.

## 11. Data Contracts

| Item | Content |
|---|---|
| Event input | Subject identifier and timestamp (SRS 11.2). Role and application are not used |
| Stored entry | Key: SubjectId and event time. Entries are only added and expire. The latest time per subject counts |
| Retention | 60 minutes plus the clock skew (OQ-15) |
| Invariants | Entries are only added. The latest time per subject wins. No write is lost with several consumers. Requests read memory only. All entries inside the retention window can be listed |
| Layout | Chosen after OQ-16. Candidate: one key per event plus a per-minute index that is changed only by an atomic add or compare-and-set. Without such an operation, OQ-16 stays blocking |
| Health thresholds | The local set counts as old when its last refresh is older than 60 seconds (twice the refresh interval). A late event keeps health degraded until 5 minutes pass without another late event. A stopped consumer can be seen only if the Messaging SDK reports receives also when no event comes (OQ-16) |

Time budget for the 5-minute limit (DP-25):

| Part | Limit |
|---|---|
| Event delivery | 270 seconds |
| Background refresh of the local set | 30 seconds |
| Total | 300 seconds |

`Auth.Revocation.MaxLagSeconds` defaults to 300. The lag is measured up to the use in memory, so it includes the refresh and fits the 5-minute limit.

## 12. Security Requirements

- Compare without clock skew. If `iat` is earlier than the event time, refuse.
- An event without a readable subject or time is not dropped silently: log an error and let the Messaging SDK handle it as failed.
- No token is stored; the entry holds an identifier and a time.
- When the shared cache is unavailable, continue with known data and report degraded (interim rule, OQ-16).

## 13. Authorization Requirements

Any token of the subject is refused, whatever the role or application in the event, as FR-008 states.

## 14. Validation Rules

- The check acts only on received events. Role changes that raise no event are not covered (OQ-37).
- The event's subject identifier must be comparable with SubjectId, including the issuer (OQ-14).
- A token without `iat` is refused while the check is enabled.
- An older event never replaces a later time.

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| Token issued before the event | 401 `AUTH_UNAUTHENTICATED`, reason `revoked` | VE-016 |
| Events later than the limit | Health degraded, alert signal | FR-008 |

## 16. Edge Cases

- A new instance starts: it loads the set before it reports ready. If the cache is unreachable, it tries again for a limited time and then starts degraded. The time limit is part of OQ-16.
- The shared write fails: the message is not completed and comes again, so no revocation is lost. With a log-style transport, the consumer stops its checkpoint instead (OQ-16).
- Entra tokens may carry an `iat` a few minutes before the real issue time. Then a new token could look older than the event. Measure this in both tenants before DP-09 is approved (OQ-14).
- `iat` has whole seconds while events may have fractions. A token issued in the same second can be refused once; the BFF then gets a new one.
- A new token can still carry old roles if the identity platform has not applied the change yet. The SDK cannot detect this.
- Messaging is down: the time of the last receive gets old and health becomes degraded; tokens are still accepted.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md)
- Needed by: [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md)
- External: DEP-05, DEP-08

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-011-01 | SDK-AUTH-FR-008 | After a role removal, a token issued before the change is rejected with 401 in every service within 5 minutes. |
| AC-011-02 | SDK-AUTH-FR-008 | A token issued after the change is accepted and carries the new roles. |
| AC-011-03 | SDK-AUTH-FR-008 | After IdentityDisabled, existing tokens of the subject are rejected. |
| AC-011-04 | SDK-AUTH-FR-008 | An event delayed beyond `MaxLagSeconds` turns health to degraded. |
| AC-011-05 | SDK-AUTH-FR-008 | With `Auth.Revocation.Enabled` false, no consumer is registered, no event is consumed and no token is refused for this reason. |
| AC-011-06 | SDK-AUTH-FR-008 | No request causes a call to IAM or to the shared cache for this check. |

## 19. Unit Testing Scenarios

- Comparison at, before and after the event time.
- Unordered and repeated events.
- Retention including the clock skew.

## 20. Integration Testing Scenarios

- Two service instances and one event: both refuse the old token within the limit.
- Two consumers handle two events in the same minute: both events are visible.
- Restart of an instance after an event.
- Shared cache outage and recovery.

## 21. Negative Testing Scenarios

- Event without timestamp; event with an unqualified subject.
- Token without `iat`.
- Token issued just before the event, used at minute 64.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-008 (p. 34) |
| SDK share of Part A | SS-IAM-FR-021, SS-IAM-FR-060, SS-IAM-FR-065 |
| Validation and error rules | SDK-AUTH-VE-016 |
| Design proposals used | DP-03, DP-09, DP-25 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-14 | Identity fields and time in revocation events | Blocks FR-008 | Require the qualified form. Treat the timestamp as the time of the change. |
| OQ-15 | How long revocation times are kept | Blocks FR-008 acceptance | Keep them for 60 minutes plus the clock skew (DP-09). |
| OQ-16 | Revocation event distribution, lag and cache loss | Blocks FR-008 | One consumer per service writes to the shared cache (DP-09). On cache loss continue with known data and report degraded. |
| OQ-37 | Detecting role changes made outside the Identity Integration API | Blocks end-to-end acceptance of FR-008 | The SDK acts on the events it receives. Changes without an event last until the token expires. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Ask IAM on each request | Forbidden by FR-008 |
| Shorter token lifetime | Owned by IAM; more sign-in traffic |
| Deliver each event to every instance | Needs a Messaging SDK feature that is not confirmed. The rule "latest time wins" works with both ways, so this can be added later |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Two consumers overwrite the same index | Security | Atomic add or compare-and-set only; OQ-16 | R-10 |
| The five-minute limit depends on the publisher, messaging and cache | Failure | Measure the SDK share; end-to-end proof in US-046 | R-10 |
| The `iat` of new tokens is earlier than the real issue time | Failure | Measure in phase 0 (US-001) | R-10 |
