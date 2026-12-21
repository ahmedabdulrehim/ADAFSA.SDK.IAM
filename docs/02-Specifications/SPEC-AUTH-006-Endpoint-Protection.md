# SPEC-AUTH-006 Endpoint protection and PublicRead

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-006

## 2. Feature Name

Endpoint protection and PublicRead

## 3. Purpose

Make every endpoint require a valid caller unless the service states otherwise, and allow public reading only in a narrow, visible way.

## 4. Business Context

A forgotten attribute must not open an endpoint. Public portals still need to show public data, so the SRS defines PublicRead: no user, but always a registered channel.

## 5. Scope

### In scope

- Default protection of unmarked endpoints.
- The PublicRead marker, its start-up checks and its start-up list.
- Enforcement independent of API Management, channel, network or mesh.

### Out of scope

- Permission rules (SPEC-AUTH-007).
- Token checks at API Management.
- Content of the public projection, which the service defines.
- Browser-facing BFF endpoints that use a session cookie instead of a token, including sign-in and callback endpoints. The SRS does not say how the SDK treats them (OQ-39). Under the interim rule, a BFF host does not call `AddUdpAuth` or `UseUdpAuth`.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-005 | Must | Endpoints shall be protected by default. Public read access shall need an explicit PublicRead marker on the endpoint: the endpoint is read-only, the caller presents a valid channel client token with no end-user, and only the declared public projection is returned. The SDK shall list every PublicRead endpoint at start-up in the service log for review. |
| SDK-AUTH-FR-023 | Must | Authorization shall be enforced in the service whether or not API Management or the channel already checked it. UI checks shall not replace it. |
| SDK-AUTH-FR-024 | Must | Internal service-to-service requests shall be authenticated and authorized like external ones. Network location shall grant no trust. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Fallback policy | Requires a User principal on every endpoint without a marker |
| PublicRead marker | Marks a read-only endpoint and names the declared public response type |
| Endpoint inspector | At start-up checks markers and writes the PublicRead list to the log |
| Delegation slot | The fallback and PublicRead policies call the internal interface `IDelegationCheck`. SPEC-AUTH-008 supplies it; until then it refuses any acting-for header |

## 9. Architecture Interactions

The inspector reads the endpoint list after the service has mapped its endpoints. At request time, the endpoint's marker selects the fallback policy, the PublicRead policy or a permission policy.

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `[PublicRead]` | AspNetCore | Marks a controller action |
| `.PublicRead()` | AspNetCore | Marks a minimal API endpoint |

How the projection type is declared is open (OQ-06). Interim rule: the marker accepts the response type and the inspector lists it.

## 11. Data Contracts

Start-up log entry per PublicRead endpoint: HTTP method, route pattern and declared response type.

| Endpoint | Caller with user token | Caller with channel client token | Other application token | No token |
|---|---|---|---|---|
| Unmarked | Allowed | 401 | 401 | 401 |
| PublicRead | 401 (OQ-07) | Allowed | 401 | 401 |
| Permission | SPEC-AUTH-007 | SPEC-AUTH-007 | SPEC-AUTH-007 | 401 |

## 12. Security Requirements

- No configuration switch turns protection off.
- Source address, host name, mesh headers and gateway headers grant nothing.
- ASP.NET Core's own anonymous marker must not bypass the SDK. An endpoint that uses it makes start-up fail, except health endpoints (OQ-08).

## 13. Authorization Requirements

- Unmarked endpoint: a valid token with a User principal.
- PublicRead endpoint: a valid channel client token with no end-user.

## 14. Validation Rules

| Rule | Result |
|---|---|
| PublicRead on a method other than GET or HEAD | Start-up fails |
| PublicRead together with a permission marker | Start-up fails |
| PublicRead on an endpoint with no method restriction | Start-up fails |
| Authorization metadata that is not an SDK marker (plain authorize attribute, role list, named policy) on a non-health endpoint | Start-up fails. The default policy equals the fallback policy |
| Anonymous marker on a non-health endpoint | Start-up fails. A health endpoint is one mapped with the .NET health check mapping, on any port. The SDK logs a warning when it is not on a separate management port (OQ-08). No other route or name counts |

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| Protected endpoint without a token | 401 `AUTH_UNAUTHENTICATED` | VE-001 |
| PublicRead without a channel client token | 401 `AUTH_UNAUTHENTICATED` | FR-005 |

## 16. Edge Cases

- Endpoints added by libraries, such as API documentation pages, are unmarked and therefore protected. Known limit: a library endpoint with its own authorization metadata makes start-up fail. The service removes it or maps it with an SDK marker (OQ-08).
- Endpoints added after start-up are covered by the fallback policy but not by the list.
- Health probes cannot send a token. Interim rule: separate management port (OQ-08).
- A route that matches nothing: the framework answers 404. No protected data is involved.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-003](SPEC-AUTH-003-Token-Validation.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md)
- Needed by: [SPEC-AUTH-007](SPEC-AUTH-007-Permission-Authorization.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-006-01 | SDK-AUTH-FR-005 | An endpoint without any marker rejects a call without a user token with 401. |
| AC-006-02 | SDK-AUTH-FR-005 | A PublicRead endpoint rejects a call without a channel client token with 401. |
| AC-006-03 | SDK-AUTH-FR-005 | The start-up log lists every PublicRead endpoint. |
| AC-006-04 | SDK-AUTH-FR-005 | PublicRead on a write operation makes start-up fail. |
| AC-006-05 | SDK-AUTH-FR-023 | A direct call inside the cluster gives the same 401 or 403 as a call through API Management. |
| AC-006-06 | SDK-AUTH-FR-024 | An internal call without a token is rejected with 401. |

## 19. Unit Testing Scenarios

- Marker combinations and method rules.
- Policy selection per endpoint type.

## 20. Integration Testing Scenarios

- All cells of the caller table above, for minimal APIs and controllers.
- Start-up log of a service with two PublicRead endpoints.

## 21. Negative Testing Scenarios

- Anonymous marker on a normal endpoint.
- A plain authorize attribute with a role list.
- A request handled by terminal middleware outside endpoint routing: not supported, and refused.
- Forwarded-for and mesh identity headers without a token.
- PublicRead on POST.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-005 (p. 34), SDK-AUTH-FR-023 (p. 38), SDK-AUTH-FR-024 (p. 38) |
| SDK share of Part A | SS-IAM-FR-053, SS-IAM-FR-082 |
| Validation and error rules | SDK-AUTH-VE-001 |
| Design proposals used | DP-06, DP-14 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-06 | Public projection of PublicRead | Blocks part of FR-005 | The marker carries the declared response type for the start-up list. The service returns that type. |
| OQ-07 | User tokens on PublicRead, and application tokens on unmarked endpoints | Before FR-005 acceptance | Literal reading: both are rejected with 401. |
| OQ-08 | Endpoints that cannot carry a token | Before first deployment | A health endpoint is one mapped with the .NET health check mapping, on any port. The SDK logs a warning when it is not on a separate management port, which is not routed by API Management. |
| OQ-39 | Use of the SDK in BFFs | Before BFFs adopt the SDK | Browser-facing BFF endpoints are not covered. A BFF host does not call AddUdpAuth or UseUdpAuth. It may use AddUdpAuthCore for workload calls only. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Require a marker on every endpoint and fail if missing | SRS defines a safe default instead |
| Allow PublicRead without any token | FR-005 says no endpoint accepts a call without a token |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| Authorization metadata that is not an SDK marker bypasses the SDK | Security | Start-up fails on it (section 14) | - |
| The channel client rule is open | Failure | PublicRead is tested with the test kit until OQ-05 is answered | R-06 |
| BFF hosts cannot use the inbound part | Failure | Decide OQ-39 first | R-13 |
