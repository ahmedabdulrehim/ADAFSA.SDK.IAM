# SPEC-AUTH-005 Error responses

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-005

## 2. Feature Name

Error responses

## 3. Purpose

Give every refusal one of five agreed shapes that tell the caller what to do next and reveal nothing else.

## 4. Business Context

Clear and uniform responses let channels react properly: sign in again, step up, stop or retry later. Uniform bodies also keep attackers from learning which check failed.

## 5. Scope

### In scope

- The response writer for 401, 403 and 503.
- The five error codes of SRS chapter 13.
- The WWW-Authenticate header.
- The correlation ID in each response.

### Out of scope

- Deciding the outcome (003, 006, 007, 008, 010, 011).
- Errors raised by service code.
- The common envelope schema, which belongs to the Common SRS (OQ-03).

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-050 | Must | A missing, invalid or expired token shall return HTTP 401 with a WWW-Authenticate Bearer header and the common error envelope with error code AUTH_UNAUTHENTICATED and a correlation ID. The response shall not reveal which check failed. |
| SDK-AUTH-FR-051 | Must | An authenticated caller without the required permission shall receive HTTP 403 with the common error envelope (AUTH_FORBIDDEN, or AUTH_DELEGATION_DENIED for delegation). The response shall not reveal the policy or the missing permission. |
| SDK-AUTH-FR-052 | Must | When validation cannot be completed because issuer metadata or the delegation resolver is unavailable, the SDK shall fail closed and return HTTP 503 with AUTH_DEPENDENCY_UNAVAILABLE, distinct from 401 and 403. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Outcome model | Closed list of five refusals with their data |
| Response writer | The only place that writes a refusal |
| Envelope formatter | Writes the common envelope. Until the schema is known, it writes a JSON object with `errorCode` and the correlation ID |

## 9. Architecture Interactions

Authentication, endpoint protection, authorization and delegation return an outcome. The writer turns it into a response and gives the same outcome to SPEC-AUTH-014 for logging. No other component sets a status code.

## 10. Public API Contracts

No public types. The HTTP responses below are the contract.

## 11. Data Contracts

| Outcome | HTTP | errorCode | WWW-Authenticate |
|---|---|---|---|
| Unauthenticated | 401 | `AUTH_UNAUTHENTICATED` | `Bearer` |
| Step-up required | 401 | `AUTH_STEP_UP_REQUIRED` | `Bearer error="insufficient_user_authentication", acr_values="<level>"` |
| Forbidden | 403 | `AUTH_FORBIDDEN` | None |
| Delegation denied | 403 | `AUTH_DELEGATION_DENIED` | None |
| Dependency unavailable | 503 | `AUTH_DEPENDENCY_UNAVAILABLE` | None |

Body: common error envelope with `errorCode` and correlation ID. Other fields follow the Common SRS.

## 12. Security Requirements

- Bodies for the same code are identical except for the correlation ID.
- No body or header names the failed check, policy, permission or role. The step-up level is the only exception, required by FR-028.
- No token, claim or exception text in a response.

## 13. Authorization Requirements

None of its own.

## 14. Validation Rules

- Every refusal carries a correlation ID equal to the one in logs and trace. Interim source until OQ-03: the trace ID of the current request activity.
- A response that has already started cannot be changed. Log the outcome and abort the connection.

## 15. Error Handling

If writing the envelope fails, send the status code and header without a body. Never turn a refusal into success.

## 16. Edge Cases

- Several outcomes are possible. The decision order of SPEC-AUTH-007 picks one.
- A HEAD request gets status and headers only.
- The caller sends no correlation ID. The platform rule decides; see OQ-03.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md)
- Needed by: [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-010](SPEC-AUTH-010-Asserted-End-User.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-005-01 | SDK-AUTH-FR-050 | Expired and forged tokens return identical 401 bodies apart from the correlation ID, with a WWW-Authenticate Bearer header. |
| AC-005-02 | SDK-AUTH-FR-050 | A request without a token returns the same body as an invalid token. |
| AC-005-03 | SDK-AUTH-FR-051 | The 403 body contains no permission, policy or role name. |
| AC-005-04 | SDK-AUTH-FR-051 | A delegation refusal carries `AUTH_DELEGATION_DENIED`; every other 403 carries `AUTH_FORBIDDEN`. |
| AC-005-05 | SDK-AUTH-FR-052 | With no valid cached keys and the issuer unreachable, requests receive 503 with `AUTH_DEPENDENCY_UNAVAILABLE`, never 200. |

## 19. Unit Testing Scenarios

- One test per outcome for status, code and header.
- Body comparison for all reason categories of 401.

## 20. Integration Testing Scenarios

- All five outcomes through the reference service, for a minimal API and a controller.
- Correlation ID equality between response, log and trace.

## 21. Negative Testing Scenarios

- Search all refusal bodies for permission names, role names and token fragments.
- Force an exception in the authentication handler: the caller gets a refusal, not an access.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-050 (p. 42), SDK-AUTH-FR-051 (p. 43), SDK-AUTH-FR-052 (p. 43) |
| SDK share of Part A | - |
| Validation and error rules | - |
| Design proposals used | DP-03 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-03 | Common SRS content | Blocks the error contract | Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version. |
| OQ-30 | Unknown key while metadata is unreachable | Before FR-052 acceptance | 503, because validation could not be completed. The request is refused either way. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Use the framework's default empty 401 and 403 | The Common SRS envelope and codes are required |
| Return a reason to help developers | FR-050 forbids it. Reasons are in the logs |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| The envelope schema changes the public behaviour | Failure | Replaceable formatter; no stable version before OQ-03 | R-01 |
