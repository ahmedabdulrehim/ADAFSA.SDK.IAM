# SPEC-AUTH-007 Permission-based authorization and step-up

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Status: draft for approval. Owner: Auth SDK team.
Open questions (OQ) and design proposals (DP) are explained in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md) and [Assumptions-Register](../01-Requirements-Analysis/Assumptions-Register.md). Template rules (TPL, TCN) are in [Engineering-Conventions](../00-Template-Analysis/Engineering-Conventions.md) and [Template-Constraints](../00-Template-Analysis/Template-Constraints.md). Short IDs such as FR-001 mean SDK-AUTH-FR-001.

## 1. Specification ID

SPEC-AUTH-007

## 2. Feature Name

Permission-based authorization and step-up

## 3. Purpose

Let a service declare named permissions and have the SDK decide, inside the process, whether a caller meets them.

## 4. Business Context

Roles differ per service and per delivery wave. If endpoints name permissions, not roles, the mapping can change in one place. Sensitive operations can also ask for a stronger sign-in.

## 5. Scope

### In scope

- Permission declaration and the two endpoint markers.
- The seven standard requirement types.
- Resource-level handler interface.
- Privileged requirement and step-up.
- The decision order for the whole SDK.

### Out of scope

- The permission catalogue of any service.
- Business rules and data filtering.
- The delegation check itself. This specification offers the place for it, and SPEC-AUTH-008 fills it.

## 6. Functional Requirements

| Requirement | Priority | Text (SRS) |
|---|---|---|
| SDK-AUTH-FR-020 | Must | The SDK shall provide policy-based authorization: a service declares named permissions in code and maps each one to requirements; endpoints reference permissions, not raw roles. |
| SDK-AUTH-FR-021 | Must | The SDK shall provide these standard requirement types: required scope, required role, required application role (for Service and ExternalSystem callers), required principal type, minimum assurance level, required delegation context and privileged access (FR-025). |
| SDK-AUTH-FR-022 | Must | The SDK shall provide a resource-level authorization extension point (for example ownership or organizational scope checks). The SDK shall contain no business rules; the logic belongs to the service. |
| SDK-AUTH-FR-025 | Must | The SDK shall provide a privileged requirement type that combines an administrative role with a minimum assurance level, for administrative operations. |
| SDK-AUTH-FR-027 | Must | Access decisions shall be evaluated in-process by ASP.NET Core authorization policies inside the SDK. The Rule Decision Engine shall be used only for business decisions, never for access control. |
| SDK-AUTH-FR-028 | Must | When a User principal is below the minimum assurance level of the requested permission, the SDK shall return HTTP 401 with a WWW-Authenticate Bearer header carrying error "insufficient_user_authentication" and the required acr values (RFC 9470), and error code AUTH_STEP_UP_REQUIRED. |

## 7. Non-Functional Requirements

None owned by this specification.

## 8. Component Responsibilities

| Component | Responsibility |
|---|---|
| Permission registry | Holds declared permissions; read-only after start-up |
| Policy provider | Gives ASP.NET Core one policy per permission |
| Policy handler | One SDK handler per policy runs steps 5 to 9 in order and stops at the first failure (DP-24). ASP.NET Core would otherwise run all handlers, also after a failure |
| Requirement evaluators | One per requirement type; no network calls except delegation |
| Outcome mapper | The single place that turns a failed requirement into an outcome |
| Resource handler interface | Passes principal and resource to service code |

## 9. Architecture Interactions

Decision order for every request (DP-03). The first failing step decides.

| Step | Check | Failure | Owner |
|---|---|---|---|
| 1 | Token present and valid | 401 `AUTH_UNAUTHENTICATED`, or 503 if keys are unavailable | 003 |
| 2 | Principal can be mapped | 401 `AUTH_UNAUTHENTICATED` | 004 |
| 3 | Token not older than a revocation event | 401 `AUTH_UNAUTHENTICATED` | 011 |
| 4 | Asserted end-user comes from a trusted client | 403 `AUTH_FORBIDDEN` | 010 |
| 5 | Endpoint marker allows this kind of caller | 401 `AUTH_UNAUTHENTICATED` | 006 |
| 6 | Scope, role, application role and principal type | 403 `AUTH_FORBIDDEN` | 007 |
| 7 | Privileged requirement, including its assurance | 403 `AUTH_FORBIDDEN` (OQ-04) | 007 |
| 8 | Minimum assurance of the permission | User: 401 `AUTH_STEP_UP_REQUIRED`. Others: 403 `AUTH_FORBIDDEN` | 007 |
| 9 | Acting-for context, if sent (on any endpoint) or required by the permission | 403 `AUTH_DELEGATION_DENIED`, or 503 | 008 |
| 10 | Resource handler, called by the service | 403 `AUTH_FORBIDDEN` | Service |

Step 6 comes before step 8 so that a user is not asked to step up for an operation that would be refused anyway. The remote check comes last because it costs most.

## 10. Public API Contracts

| Member | Package | Contract |
|---|---|---|
| `AddPermission(name, requirements)` | Core | Declares one permission. All listed requirements must be met |
| `[RequirePermission("name")]` | AspNetCore | Protects a controller action |
| `.RequirePermission("name")` | AspNetCore | Protects a minimal API endpoint |
| `IResourceAuthorizationHandler<T>` | Core | Receives principal and resource, returns allowed or not |

An endpoint carries at most one permission marker. Several conditions are expressed inside one permission.

## 11. Data Contracts

| Requirement type | Parameter | Met when |
|---|---|---|
| Scope | Scope names | The principal has at least one of them |
| Role | Role names | A User has at least one of them |
| Application role | Role names | A Service or ExternalSystem has at least one of them |
| Principal type | Types | The principal's type is listed |
| Minimum assurance | Level | The principal's level is equal or higher |
| Delegation context | None | A verified acting-for context exists |
| Privileged | Admin role and level | Both the role and the level are met |

"At least one" is a proposal; the SRS does not define how several values combine.

## 12. Security Requirements

- Evaluation errors count as "not met", except dependency failures at step 9: resolver error, timeout or open circuit, or no workload token for the resolver. These give 503 `AUTH_DEPENDENCY_UNAVAILABLE` (FR-052, VE-008).
- An endpoint that names an undeclared permission makes start-up fail (DP-14).
- The SDK has no dependency on the Rule Decision Engine.
- Minimum assurance from code and from settings: the higher applies (DP-10).

## 13. Authorization Requirements

This specification is the authorization model. A required delegation context is checked at step 9, after the resolver has answered.

## 14. Validation Rules

- Permission names are not empty and unique. Compare them exactly.
- Each permission has at least one requirement.
- `Auth.Assurance.MinimumByPermission` must name only declared permissions; an unknown name makes start-up fail.
- Two permission markers on one endpoint make start-up fail.

## 15. Error Handling

| Condition | Outcome | SRS rule |
|---|---|---|
| Required permission not met | 403 `AUTH_FORBIDDEN`; logged with permission and subject | VE-006 |
| User below the minimum assurance | 401 `AUTH_STEP_UP_REQUIRED` with the required level | VE-015 |
| Service or ExternalSystem below the minimum | 403 `AUTH_FORBIDDEN` | FR-028 |
| Privileged requirement with too low assurance | 403 `AUTH_FORBIDDEN` | FR-025 |

## 16. Edge Cases

- A permission that has both a privileged requirement and a minimum assurance: 403 is returned (DP-08). This departs from the text of FR-028 until OQ-04 is decided.
- The asserted user's level does not satisfy a requirement (OQ-27).
- A resource handler throws: refuse and log.
- No handler is registered for a resource type: refuse and log an error.

## 17. Dependencies

- Needs: [SPEC-AUTH-002](SPEC-AUTH-002-Configuration-and-Startup.md), [SPEC-AUTH-004](SPEC-AUTH-004-UDP-Principal.md), [SPEC-AUTH-005](SPEC-AUTH-005-Error-Responses.md), [SPEC-AUTH-006](SPEC-AUTH-006-Endpoint-Protection.md)
- Needed by: [SPEC-AUTH-008](SPEC-AUTH-008-Delegation.md), [SPEC-AUTH-014](SPEC-AUTH-014-Observability.md), [SPEC-AUTH-015](SPEC-AUTH-015-TestKit-Conformance-Guide.md)
- External: none in SRS chapter 16

## 18. Acceptance Criteria

| ID | Requirement | Criterion |
|---|---|---|
| AC-007-01 | SDK-AUTH-FR-020 | An endpoint marked with a permission rejects a caller who does not meet its requirements with 403. |
| AC-007-02 | SDK-AUTH-FR-021 | Each of the seven requirement types can be declared and is enforced. |
| AC-007-03 | SDK-AUTH-FR-021 | A UAE PASS user below the configured minimum assurance receives the step-up response. |
| AC-007-04 | SDK-AUTH-FR-022 | A service registers a resource handler and receives the principal and the resource. |
| AC-007-05 | SDK-AUTH-FR-025 | An admin operation called with the admin role but without the required assurance is rejected with 403. |
| AC-007-06 | SDK-AUTH-FR-027 | With the Rule Decision Engine unavailable, authentication and authorization still complete. |
| AC-007-07 | SDK-AUTH-FR-028 | A Basic user calling a permission that needs Verified receives 401 with error `insufficient_user_authentication` and `acr_values` Verified. |
| AC-007-08 | SDK-AUTH-FR-028 | A Service caller below a minimum receives 403. |

## 19. Unit Testing Scenarios

- Each requirement type: met, not met, missing data.
- Outcome mapper: every row of the decision table.
- Stricter-level rule for code and settings.

## 20. Integration Testing Scenarios

- One endpoint per requirement type in the reference service.
- Precedence: a request that fails at two steps gets the outcome of the earlier step.
- Resource handler for an owned and a foreign resource.
- A request that fails at step 6 and carries an acting-for header causes no resolver call.

## 21. Negative Testing Scenarios

- Undeclared permission, duplicate permission and two markers on one endpoint.
- A role with the right name in a user token, used where an application role is required.
- An exception inside an evaluator.

## 22. Source Requirement References

| Kind | References |
|---|---|
| Owned requirements | SDK-AUTH-FR-020 (p. 37), SDK-AUTH-FR-021 (p. 37), SDK-AUTH-FR-022 (p. 37), SDK-AUTH-FR-025 (p. 38), SDK-AUTH-FR-027 (p. 38), SDK-AUTH-FR-028 (p. 39) |
| SDK share of Part A | SS-IAM-FR-007, SS-IAM-FR-016 |
| Validation and error rules | SDK-AUTH-VE-006, SDK-AUTH-VE-008, SDK-AUTH-VE-015 |
| Design proposals used | DP-03, DP-08, DP-10, DP-14, DP-24 |

## 23. Open Questions

| ID | Title | Level | Interim rule |
|---|---|---|---|
| OQ-04 | Privileged access below minimum assurance: 403 or 401 | Blocks FR-025 acceptance | Follow each text literally (DP-08). |
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers. |
| OQ-17 | Source of the workforce assurance level and orgUnit | Before integration test | Follow the claims map in 12.3. Missing means Basic. The literal `amr` and `acr` values are taken from the token measurement of TASK-004 and confirmed by the IAM team before the integration test. |
| OQ-26 | Minimum assurance in code and in settings | Before FR-021 acceptance | The higher level applies (DP-10). |
| OQ-27 | Assurance of application callers and asserted users | Before FR-021 acceptance | Literal reading: 403 for application callers. The asserted level never satisfies a requirement. |

## 24. Alternatives and Risks

### Alternatives

| Option | Why not chosen |
|---|---|
| Rule Decision Engine for access decisions | Excluded by DR-02 and FR-027 |
| Roles on endpoints | FR-020 requires permissions |
| Stop at 403 for every missing assurance | Breaks FR-028 |

### Risks and limits

| Risk | Kind | Mitigation | Plan risk |
|---|---|---|---|
| FR-025 and FR-028 conflict for users | Failure | One outcome mapper holds the choice (DP-08) | R-07 |
| The remote check runs for refused requests | Scalability | One handler stops at the first failure (DP-24) | - |
