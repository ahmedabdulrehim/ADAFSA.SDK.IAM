# Implementation Phases

Each phase ends with a buildable solution and a green pipeline run. Risks are in the [Risk-Register](Risk-Register.md), questions in the [Open-Questions-Register](../01-Requirements-Analysis/Open-Questions-Register.md).

## Phase 0: Readiness

**Objective.** Close the decisions that block design and get access.

**Scope.** Questions, design proposals, access. No code.

| Item | Content |
|---|---|
| Deliverables | Decision records; access to repository, feed, agents and test tenants |
| Specifications covered | SPEC-AUTH-001, SPEC-AUTH-002 |
| Depends on | Nothing |
| Stories | US-001 |
| Project and package impact | None |
| Required interfaces | None |
| Testing strategy | Review by a second person |
| Risks | R-01, R-02, R-13 |
| Open decisions | All questions with level "Blocks"; WA-01 |

**Technical approach.** Decision meetings with named owners. Answers go into the registers first and then into the specifications.

**Entry criteria**

- This baseline is available to the decision owners

**Exit criteria**

- Every blocking question has an answer, or an owner and a date
- OQ-33 is answered, or DP-26 is approved as the interim rule
- All design proposals and WA-01 are decided
- Repository and feed access work

**Definition of Done.** All tasks of the phase are completed and reviewed. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 1: Foundation

**Objective.** Have a buildable, checked solution that refuses unsafe settings.

**Scope.** Repository, build, pipeline, quality gates, settings, start-up guards, telemetry facade.

| Item | Content |
|---|---|
| Deliverables | Solution with three packages; validation-only pipeline run; settings model and validator; environment guard; telemetry facade |
| Specifications covered | SPEC-AUTH-001, SPEC-AUTH-002, SPEC-AUTH-003, SPEC-AUTH-013, SPEC-AUTH-014 |
| Depends on | Phase 0 |
| Stories | US-002, US-003, US-004, US-005, US-006, US-007, US-035 |
| Project and package impact | All projects are created. The template repository needs a change by its owners. |
| Required interfaces | `AddUdpAuth`, `UseUdpAuth`, `AddUdpAuthCore` |
| Testing strategy | Unit tests per validation rule; host start tests; negative samples for each gate |
| Risks | R-03, R-04 |
| Open decisions | OQ-02, OQ-19 |

**Technical approach.** Build the template parts first, so that each later change is checked. The telemetry facade comes now because every later feature writes through it.

**Entry criteria**

- Phase 0 exit; DP-01, DP-02 and DP-04 approved

**Exit criteria**

- Validation-only run is green
- Every guard case of VE-012 and VE-013 passes
- The API, dependency and banned-symbol gates each fail on a sample

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 2: Authentication core

**Objective.** Accept valid tokens only and give services one principal.

**Scope.** Test issuer, resilience base, token validation, principal, error responses.

| Item | Content |
|---|---|
| Deliverables | Test issuer and builders; validation for several issuers; key lifecycle; principal and accessor; error writer |
| Specifications covered | SPEC-AUTH-003, SPEC-AUTH-004, SPEC-AUTH-005, SPEC-AUTH-013, SPEC-AUTH-015 |
| Depends on | Phase 1 |
| Stories | US-030, US-039, US-016, US-008, US-009, US-010, US-011, US-012, US-013, US-014, US-015 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Principal, Validation, Resilience, Caching, Errors); `.AspNetCore` (Authentication, Errors); `.TestKit` |
| Required interfaces | `UdpPrincipal`, `IUdpPrincipalAccessor`, `UdpAuthTestKit` |
| Testing strategy | Attack tokens; issuer separation; outage with a controlled clock; 1,000 parallel requests |
| Risks | R-01, R-05, R-06 |
| Open decisions | OQ-03, OQ-05, OQ-17, OQ-18, OQ-25 |

**Technical approach.** The test issuer comes first, because every test needs tokens. Then the error writer, one issuer, several issuers, key lifecycle and mapping. A first latency measurement ends the phase.

**Entry criteria**

- Phase 1 exit

**Exit criteria**

- VE-002 to VE-005, VE-009 and VE-010 pass
- No mix of principals under 1,000 parallel requests
- Application callers are classified, or refused under DP-21

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 3: Authorization

**Objective.** Protect every endpoint and decide by named permission.

**Scope.** Default protection, PublicRead, permissions, requirement types, step-up, resource checks.

| Item | Content |
|---|---|
| Deliverables | Fallback policy; endpoint inspector; permission registry; requirement types; outcome mapper; resource handler |
| Specifications covered | SPEC-AUTH-002, SPEC-AUTH-005, SPEC-AUTH-006, SPEC-AUTH-007, SPEC-AUTH-008 |
| Depends on | Phase 2 |
| Stories | US-017, US-018, US-047, US-019, US-020, US-021, US-022 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Authorization); `.AspNetCore` (Authorization) |
| Required interfaces | `AddPermission`, `RequirePermission`, `PublicRead`, `IResourceAuthorizationHandler<T>` |
| Testing strategy | Decision table tests; caller table for minimal APIs and controllers; start-up failures |
| Risks | R-01, R-07 |
| Open decisions | OQ-04, OQ-06, OQ-07, OQ-08, OQ-26 |

**Technical approach.** Start with the safe default and add permissions on top. The delegation requirement refuses until phase 5.

**Entry criteria**

- Phase 2 exit; DP-03 approved

**Exit criteria**

- All rows of the decision table except revocation (step 3), asserted user (step 4) and delegation (step 9) pass
- A new service is protected with two calls

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 4: Outbound identity

**Objective.** Call other services with the right token and without secrets.

**Scope.** Workload credential, named clients, on-behalf-of, forward.

| Item | Content |
|---|---|
| Deliverables | Shared credential; outbound handler; token cache; proof of the exchange in both tenants |
| Specifications covered | SPEC-AUTH-012 |
| Depends on | Phase 1, Phase 2 |
| Stories | US-031, US-032, US-033 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Outbound) |
| Required interfaces | `AddUdpOutbound`, workload credential, `OutboundTokenException` |
| Testing strategy | Mode table; parallel calls with an empty cache; two services in a chain; manual proof in AKS |
| Risks | R-06, R-08 |
| Open decisions | OQ-20, OQ-21, OQ-35 |

**Technical approach.** Prove the exchange in the real tenants before the code is written. Workload mode does not wait for it.

**Entry criteria**

- Phase 2 exit. Phase 3 is not needed

**Exit criteria**

- No secret in the DEV deployment
- The mode-table test shows that an external client is refused a user token
- On-behalf-of works in both tenants, or the limit is recorded

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 5: Delegation and actor context

**Objective.** Let users act for others only with a verified grant, and show who acted.

**Scope.** Preview release, then delegation check, grant cache, actor context, message consumers, asserted user.

| Item | Content |
|---|---|
| Deliverables | Preview packages for pilot teams; resolver interface and default client; grant cache; DelegationRevoked consumer; actor context; trust gate |
| Specifications covered | SPEC-AUTH-001, SPEC-AUTH-007, SPEC-AUTH-008, SPEC-AUTH-009, SPEC-AUTH-010, SPEC-AUTH-013 |
| Depends on | Phase 1, Phase 2, Phase 3, Phase 4 |
| Stories | US-023, US-024, US-025, US-026, US-027, US-045 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Delegation, ActorContext, AssertedUser); `.TestKit` |
| Required interfaces | `IDelegationResolver`, `IActorContextProvider` |
| Testing strategy | Grant, refusal, outage; event during a check; message round trip; assertions from untrusted clients |
| Risks | R-01, R-09 |
| Open decisions | OQ-09, OQ-10, OQ-11, OQ-12, OQ-13, OQ-27, OQ-28, OQ-29 |

**Technical approach.** Build against the fake resolver first. The default resolver, envelope adapter and assertion reader wait for the contracts of other teams.

**Entry criteria**

- For US-045: its listed story dependencies are merged; interim rules are allowed
- For the other stories: phases 3 and 4 exit, because the resolver call needs the workload token
- For US-023, US-024 and US-026 also: contracts of OQ-10, OQ-11 and OQ-29 known

**Exit criteria**

- VE-007 and VE-008 pass
- Two instances drop a revoked grant
- No message contains a token

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. US-027 waits for other organizations and is needed only for production use. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 6: Revocation

**Objective.** Refuse older tokens within 5 minutes after a role change or account block.

**Scope.** Event consumer, shared store, token check, lag signal.

| Item | Content |
|---|---|
| Deliverables | Revocation store with background refresh; token check; health source; operations page |
| Specifications covered | SPEC-AUTH-011 |
| Depends on | Phase 2 |
| Stories | US-028, US-029 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Revocation); `.TestKit` |
| Required interfaces | None public |
| Testing strategy | Two instances with one event; restart; cache outage; unordered events |
| Risks | R-01, R-10 |
| Open decisions | OQ-14, OQ-15, OQ-16, OQ-37 |

**Technical approach.** The request path reads memory only. A background refresh keeps the recent set up to date.

**Entry criteria**

- Stories US-012, US-016 and US-030 merged; OQ-14 and OQ-16 answered. Phases 3 to 5 are not needed

**Exit criteria**

- VE-016 passes in two instances
- The SDK share of the time limit is measured

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 7: Observability

**Objective.** Show every decision and every dependency state without leaking data.

**Scope.** Complete logs, metrics, spans, health and alert rules.

| Item | Content |
|---|---|
| Deliverables | All events and metrics; leak scan; health check; three alert rules |
| Specifications covered | SPEC-AUTH-014 |
| Depends on | Phase 1, Phase 2, Phase 3, Phase 4, Phase 6 |
| Stories | US-036, US-037, US-038 |
| Project and package impact | `ADAFSA.Sdk.Auth` (Telemetry); `.AspNetCore` (Health) |
| Required interfaces | Names of metrics, spans and events |
| Testing strategy | Leak scan with a planted token; one record per refusal; DEV check in Azure Monitor |
| Risks | R-11 |
| Open decisions | OQ-02, OQ-03, OQ-23, OQ-34 |

**Technical approach.** Most calls exist already. This phase fills gaps and proves the whole set.

**Entry criteria**

- US-021, US-028, US-033 and US-035 merged. Delegation telemetry joins when US-023 is merged

**Exit criteria**

- The leak scan is clean
- All eight metrics are visible in DEV
- The operations team confirmed the alert rules

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.

## Phase 8: Hardening and release

**Objective.** Prove the qualities and publish the first complete version.

**Scope.** Conformance, performance, concurrency, guide, security review, release.

| Item | Content |
|---|---|
| Deliverables | Conformance suite; performance report; developer guide; security review; compliance checklist; three packages in the feed |
| Specifications covered | SPEC-AUTH-001, SPEC-AUTH-003, SPEC-AUTH-004, SPEC-AUTH-011, SPEC-AUTH-013, SPEC-AUTH-015 |
| Depends on | Phase 2, Phase 3, Phase 4, Phase 5, Phase 6, Phase 7 |
| Stories | US-034, US-040, US-041, US-042, US-043, US-044, US-046 |
| Project and package impact | All packages |
| Required interfaces | No new ones. The public API is reviewed as a whole |
| Testing strategy | Both issuers; latency; 10-minute mixed load; guide test with a new user |
| Risks | R-03, R-12 |
| Open decisions | OQ-22, OQ-32 |

**Technical approach.** Prove first and publish last. No new features.

**Entry criteria**

- Phase 7 exit

**Exit criteria**

- All mandatory criteria have evidence
- Compliance checklist complete
- Packages installed from the feed refuse a call without a token

**Definition of Done.** All stories of the phase are merged and meet their own Definition of Done. A story whose acceptance waits for a blocking question is tracked for acceptance separately and does not hold the phase. US-046 waits for other organizations and is needed only for production use. The exit criteria have evidence, and the general rules in [Definition-of-Done](Definition-of-Done.md) are met.
