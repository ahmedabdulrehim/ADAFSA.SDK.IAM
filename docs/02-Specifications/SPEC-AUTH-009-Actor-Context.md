# SPEC-AUTH-009 Actor context for audit and messages

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-009

## 2. Feature Name

Actor context for audit and messages

## 3. Purpose

Show who acted and for whom, in the same form for requests, logs, audit events and message consumers.

## 4. Business Context

Audit must name the real person and the represented party, also when the work is finished later by a message consumer. Audit code must not read tokens.

## 5. Scope

### In scope

- Actor, OnBehalfOf and CustomerContext on the principal.
- `IActorContextProvider` for the Audit Trail and Messaging SDKs.
- Rebuilding the context in a message consumer.

### Out of scope

- Writing audit events.
- Writing identifiers into the envelope, which the Messaging SDK does.
- Authorization inside consumers.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-042 | Must | The UDP principal shall expose both the acting user (Actor) and the represented party (OnBehalfOf), and both shall be available to logging and the Audit Trail SDK. |
| SDK-AUTH-FR-043 | Must | The SDK shall provide the actor context consumed by the Audit Trail SDK: actor identifier from SubjectId, actor type from principal type and identity pool (Customer pool user: Customer; Workforce pool user: Employee; Service: System; ExternalSystem: Integration), display name, and the on-behalf-of party from the verified delegation. Audit events shall not read token claims directly. |
| SDK-AUTH-FR-045 | Must | In a message consumer, the SDK shall build the actor and on-behalf-of context from the Messaging SDK envelope, so that the Audit Trail SDK works the same way as in a request. Messages shall never carry tokens. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Actor builder | Sets Actor, OnBehalfOf and CustomerContext after delegation is verified |
| `IActorContextProvider` | Gives the current actor context in requests and consumers |
| Envelope adapter | Reads actor fields from the Messaging SDK envelope |

## 9. Architecture Interactions

In a request, the provider reads the principal. In a consumer, the envelope adapter sets the context before the handler runs and clears it afterwards. The Audit Trail SDK depends on the provider interface only.

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `IActorContextProvider` | Core | Returns actor identifier, actor type, display name and on-behalf-of party, or none |

## 11. Data Contracts

Actor type (FR-043):

| Principal | Actor type |
|---|---|
| User, Customer pool | `Customer` |
| User, Workforce pool | `Employee` |
| Service | `System` |
| ExternalSystem | `Integration` |

| Field | Rule |
|---|---|
| Actor identifier | SubjectId |
| Display name | DisplayName; for display only |
| On-behalf-of | Type, identifier and GrantId of the verified context |
| CustomerContext | `Company` for a verified Establishment; otherwise `Individual` for Customer pool users; empty for others (OQ-28) |

## 12. Security Requirements

- OnBehalfOf is set only from a verified grant.
- Messages never carry tokens.
- A context from an envelope is for audit and logging only. It is not a principal and grants no permission.

## 13. Authorization Requirements

None. The actor context must not be used for access decisions.

## 14. Validation Rules

- An envelope without an actor identifier gives no context, and the adapter logs a warning.
- An unknown actor type in an envelope gives no context.

## 15. Error Handling

A missing context is returned as "none". The SDK does not stop message handling; the Audit Trail SDK decides what to do.

## 16. Edge Cases

- A consumer sends another message: the original actor must stay the actor.
- Two messages are processed in parallel: contexts must not mix.
- A scheduled job without a request or message: the provider returns the service's own identity as `System` (DP-23).

## 17. Dependencies

- Needs: [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md)
- Needed by: no other specification
- External: DEP-05, DEP-08

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-009-01 | SDK-AUTH-FR-042 | A delegated request produces logs that show both Actor and OnBehalfOf. |
| AC-009-02 | SDK-AUTH-FR-042 | CustomerContext is Company only with a verified Establishment context. |
| AC-009-03 | SDK-AUTH-FR-043 | A delegated approval gives an actor context with actor, actor type and on-behalf-of filled from the principal. |
| AC-009-04 | SDK-AUTH-FR-045 | An audit event raised in a consumer carries the actor of the originating request. |
| AC-009-05 | SDK-AUTH-FR-045 | No message produced in the test contains a token. |

## 19. Unit Testing Scenarios

- Actor type table.
- CustomerContext for each pool and party type.

## 20. Integration Testing Scenarios

- Delegated request with a fake Audit Trail SDK.
- Message round trip with parallel consumers.

## 21. Negative Testing Scenarios

- Envelope without actor, with unknown type, with a token-like value.
- Attempt to authorize with a context that came from an envelope.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-042 (p. 41), SDK-AUTH-FR-043 (p. 41), SDK-AUTH-FR-045 (p. 42) |
| SDK share of Part A | SS-IAM-FR-064 |
| Validation and error rules | - |
| Design proposals used | DP-02, DP-04, DP-23 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-28 | Audit actor for asserted users; CustomerContext for staff | Before FR-043 acceptance | Audit actor stays Integration. CustomerContext is empty outside the Customer pool. |
| OQ-29 | Identity fields of the message envelope | Blocks FR-045 | Adapter interface only. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Let the Audit Trail SDK read claims | Forbidden by FR-043 |
| Rebuild a full principal in consumers | There is no validated token, so it would look more trustworthy than it is |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Envelope fields are not defined | Failure | The adapter waits for OQ-29 | R-01 |
| Package cycle with the Messaging SDK | Failure | Envelope hook in the Messaging SDK proposed in OQ-02 | R-01 |
