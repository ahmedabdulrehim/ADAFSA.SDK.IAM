# SPEC-AUTH-014 Observability

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-014

## 2. Feature Name

Observability

## 3. Purpose

Make every authentication and authorization decision visible to operations and security, without exposing tokens or personal data.

## 4. Business Context

Security staff must see attacks and failed access. Operations must see an identity outage before users report it. The same correlation ID must lead from an error message to its log and trace.

## 5. Scope

### In scope

- Log records, metrics, spans and health checks.
- Redaction rules.
- Definitions of alert rules.

### Out of scope

- The Logging and APM SDKs and Azure Monitor setup.
- Alert thresholds, set through the OMH SLO process.
- Business audit events.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-060 | Must | The SDK shall log authentication failures (reason category), authorization denials (permission name, subject identifier, client, correlation ID) and key refresh events through the Logging SDK. |
| SDK-AUTH-FR-061 | Must | The SDK shall emit metrics through the APM SDK: validations and failures by reason, authorization denials by permission, key refreshes, outbound token acquisitions, latencies and delegation resolver calls. |
| SDK-AUTH-FR-062 | Should | The SDK shall contribute to the service health check: degraded when issuer metadata is unreachable but cached keys are valid; unhealthy when no valid keys are available. |

## 7. Non-Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-SEC-002 | Must | Tokens, secrets, credentials and claims classified Sensitive shall never appear in logs, traces, metric labels, exceptions or error responses. Token identifiers may be logged only as a hash. |
| SDK-AUTH-OBS-001 | Must | Authentication and authorization steps shall appear as spans in the distributed trace of the request through the APM SDK. |
| SDK-AUTH-OBS-002 | Must | The correlation ID returned in 401, 403 and 503 responses shall match the trace and log records of the request. |
| SDK-AUTH-OBS-003 | Should | Alert rules shall exist for a rise in authentication failures, metadata refresh failures and delegation resolver failures; thresholds are settings set through the OMH SLO process. |

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Event definitions | Names, fields and labels used by the telemetry facade. The facade itself is built in the foundation (SPEC-AUTH-002) |
| Health check | Combines key state, event lag and cache state |
| Alert definitions | Documented rules for three signals |

## 9. Architecture Interactions

The facade uses `ILogger`, `Meter` and `ActivitySource`. The Logging and APM SDKs are expected to collect from them (DP-02, OQ-02). The response writer of SPEC-AUTH-005 calls the facade once per refusal.

## 10. Public API Contracts

No public types. Metric, span and event names are part of the contract for dashboards. The names below are proposals.

## 11. Data Contracts

Log record for each 401, 403 and 503: event name, outcome, reason category, permission name (denials), SubjectId, ClientId, TokenIdHash, correlation ID and trace ID.

| Metric | Labels |
|---|---|
| `udp.auth.validations` | issuer, result, reason |
| `udp.auth.denials` | permission, outcome |
| `udp.auth.key_refreshes` | issuer, result |
| `udp.auth.outbound_tokens` | client, mode, result |
| `udp.auth.delegation_calls` | result |
| `udp.auth.validation_duration` | issuer |
| `udp.auth.outbound_token_duration` | client |
| `udp.auth.delegation_duration` | result |

Spans: validation, revocation check, authorization, delegation check and token acquisition.

| Health state | Condition |
|---|---|
| Healthy | All issuers fresh, revocation up to date |
| Degraded | Keys stale but valid, some issuers without valid keys (OQ-23), lag above the limit, or shared cache unavailable |
| Unhealthy | No issuer has valid keys |

Probe use (interim rule of OQ-23): only a startup probe uses "keys not loaded" and "revocation set not loaded". Running instances stay ready, answer 503 with the envelope, and report unhealthy as a signal only. Liveness never uses this check.

## 12. Security Requirements

- The facade has no parameter of a token or free-form claim type, so a token cannot be logged by mistake.
- Token identifiers appear only as TokenIdHash.
- Subject identifiers are allowed in logs but not in metric labels.
- Exception texts from libraries are not copied; only the reason category is recorded.

## 13. Authorization Requirements

None.

## 14. Validation Rules

- Each 401 and 403 produces exactly one record.
- Label values come from configuration or fixed lists, never from request content.
- Successful authentication is logged only if `Auth.Logging.SuccessEvents` is on. Default: off in PROD, and off elsewhere unless set (OQ-24).

## 15. Error Handling

A telemetry failure never changes the result of a request.

## 16. Edge Cases

- An untrusted issuer value must not become a label. Use `unknown`.
- A flood of invalid tokens also creates a flood of logs. Sampling is left to the Logging SDK.
- A health check must not start a metadata download itself. The key loader of SPEC-AUTH-003 does this in the background.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md), [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md), [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-011](SPEC-AUTH-011-Token-Revocation.md), [SPEC-AUTH-012](SPEC-AUTH-012-Outbound-Identity.md), [SPEC-AUTH-013](SPEC-AUTH-013-Resilience-and-Caching.md)
- Needed by: no other specification
- External: DEP-08

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-014-01 | SDK-AUTH-FR-060 | Each 401 and 403 has one structured log record with the same correlation ID. |
| AC-014-02 | SDK-AUTH-FR-060 | A key refresh is logged with issuer and result. |
| AC-014-03 | SDK-AUTH-FR-061 | All metrics in the table are visible in Azure Monitor for the reference service. |
| AC-014-04 | SDK-AUTH-FR-062 | Blocking the metadata address turns health to degraded, then unhealthy after `Auth.Keys.MaxCacheHours`. |
| AC-014-05 | SDK-AUTH-SEC-002 | A scan of all captured logs, traces, metric labels, exceptions and responses finds no token, secret or Sensitive claim. |
| AC-014-06 | SDK-AUTH-OBS-001 | The trace of a delegated request shows spans for validation, authorization and delegation. |
| AC-014-07 | SDK-AUTH-OBS-002 | The correlation ID in 401, 403 and 503 responses equals the one in log and trace. |
| AC-014-08 | SDK-AUTH-OBS-003 | Rule definitions exist for authentication failures, metadata refresh failures and resolver failures, with thresholds as settings. |

## 19. Unit Testing Scenarios

- One record per refusal, for each outcome.
- Health state table.
- Label values for unknown issuers.

## 20. Integration Testing Scenarios

- Captured telemetry of the whole integration suite, scanned for the test tokens.
- Metadata outage with a controlled clock.

## 21. Negative Testing Scenarios

- Token in the URL, in a header and in an exception message: none appears in telemetry.
- Failing log provider: the request still completes.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-060 (p. 43), SDK-AUTH-FR-061 (p. 43), SDK-AUTH-FR-062 (p. 43), SDK-AUTH-SEC-002 (p. 45), SDK-AUTH-OBS-001 (p. 45), SDK-AUTH-OBS-002 (p. 45), SDK-AUTH-OBS-003 (p. 45) |
| SDK share of Part A | - |
| Validation and error rules | - |
| Design proposals used | DP-02 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Build against .NET abstractions (DP-02). Adapters wait for the contracts. |
| OQ-03 | Common SRS content | Blocks the error contract | Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version. |
| OQ-23 | Health with several issuers | Before FR-062 acceptance | Degraded when some issuers have no valid keys, unhealthy when none has. Only a startup probe uses "keys not loaded" and "revocation set not loaded". Running instances stay ready, answer 503 and report unhealthy as a signal only. Never liveness. |
| OQ-24 | Settings refreshed without restart | Before configuration freeze | Read all settings at start-up. Use the Microsoft library defaults for key refresh. Success events are off everywhere unless set. |
| OQ-34 | Ownership and format of alert rules | Before OBS-003 acceptance | Document signals and rule logic. Leave thresholds empty. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Call the Logging and APM SDKs directly | Their contracts were not supplied; the abstractions also keep the core testable |
| Redact text after it is written | Leaks whatever the filter misses |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Health wired to liveness or readiness removes all instances at once | Failure | Startup probe only (OQ-23); warning in the guide | - |
| A token reaches telemetry | Security | Facade without token input; leak scan in every build | R-11 |
| A flood of invalid tokens floods the logs | Scalability | Sampling by the Logging SDK | - |
