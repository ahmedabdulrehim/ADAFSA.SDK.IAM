# Consolidated Review Report

EGM review of the IAM & Auth SDK baseline, uninterrupted flow: stages 5 to 9, preceded by an analysis review before the specifications were written. Each stage used fresh reviewers that had not seen the earlier conversation. The raw reports are kept unchanged in this folder.

## Reviewer status

| Stage | Lens | Reviewers | Status | Report |
|---|---|---|---|---|
| Analysis review | Before specifications | egm-zoom-out, egm-codebase-details | completed | [analysis_review_report.md](analysis_review_report.md) |
| Stage 5 | Zoom-out and inventive catalyst | egm-zoom-out, egm-inventive-catalyst | completed | [zoom_out_report.md](zoom_out_report.md) |
| Stage 6 | Comprehension (no standard, no context) | egm-comprehension | completed | [comprehension_report.md](comprehension_report.md) |
| Stage 7 | Critic: design, structure, style | egm-design, egm-structural (feature-spec standard), egm-style | completed | [critic_report.md](critic_report.md) |
| Stage 8 | Intermediate zoom-out | egm-zoom-out (zoom-out standard, earlier reports as context) | completed | [intermediate_zoom_out_report.md](intermediate_zoom_out_report.md) |
| Stage 9 | Implementation readiness | egm-implementation-readiness, egm-codebase-details (implementation-readiness standard), egm-style | completed | [implementation_readiness_report.md](implementation_readiness_report.md) |

One stage 6 reviewer stopped on a rate limit and was resumed; its report is complete. No reviewer has the status `not run`.

## Severity totals

| Stage | Blocker | Major | Nit |
|---|---|---|---|
| Analysis review | 0 | 20 | 14 |
| Stage 5 | 1 | 18 | 15 |
| Stage 6 | 0 | 15 | 10 |
| Stage 7 | 0 | 22 | 23 |
| Stage 8 | 0 | 5 | 10 |
| Stage 9 | 1 | 25 | 34 |
| **Total** | 2 | 105 | 106 |

## Prioritized action items

### Blockers

| Stage | Reviewer | Finding | Action | Status |
|---|---|---|---|---|
| Stage 5 | egm-zoom-out | B1 The inbound model does not fit BFFs, which the SRS names as SDK consumers | OQ-39, CF-31, R-13; a BFF uses `AddUdpAuthCore` only until answered | Recorded as open question with interim rule |
| Stage 9 | egm-codebase-details | B1 The API gate conflicts with the "stay at 0.1" rule | DP-27 (snapshots only grow before the stable version; base 0.2 for the first complete version); OQ-40 to the template owners | Fixed and recorded |

### Majors, grouped by theme

The 105 Majors fall into recurring themes. Each theme names its raw findings; the [Findings Register](../Findings-Register.md) gives one row per finding.

| Theme | Raw findings | Action taken | Status |
|---|---|---|---|
| Decision order and refusal of unchecked acting-for headers | Stage 5 zoom-out M2; Stage 6 M5; Stage 7 design M1, M2, M3 | Ten-step order (DP-03), step 9 refuses unchecked headers on every endpoint, one composite handler (DP-24), step-9 dependency failures give 503 | Fixed |
| Preview release and phase gates | Stage 5 zoom-out M10; Stage 6 M1, M2, M4; Stage 7 structural M4; Stage 8 M1; Stage 9 IR M9 | US-045 with SPEC-AUTH-001 rule and AC-001-07; gated by its own story dependencies; limits stated in release notes | Fixed |
| BFF use of the SDK | Stage 5 zoom-out B1; Stage 7 design M10 | OQ-39 with interim rule, CF-31, R-13 | Recorded as open question |
| Revocation design | Analysis M2; Stage 5 zoom-out M6, M9, inventive M3, M4; Stage 6 M13 to M15; Stage 7 design M4; Stage 8 M5 | Memory-only read, invariants instead of layout, layout after OQ-16, lag rules in DP-25 | Fixed; layout waits for OQ-16 |
| Delegation concurrency and cache | Stage 5 inventive M5; Stage 7 design M5; Stage 8 M4 | Shared call removed; resolver pipeline limits parallel calls | Fixed |
| Outbound identity and on-behalf-of | Analysis M1, M9; Stage 5 zoom-out M8, inventive M1, M2; Stage 6 M10, M11; Stage 7 design M7, M8; Stage 9 IR M4 | Mode table, DP-18, audience rule, 401 drop limit, DP-28 library split | Fixed; tenant values wait for OQ-35 |
| Health and dependency failures | Stage 5 zoom-out M7; Stage 6 M7; Stage 7 design M3, M6; Stage 8 M3 | Health on mapping metadata, readiness not tied to issuer outage, 503 contract | Fixed |
| Unrecorded decisions and constants | Stage 8 M2; Stage 9 IR M3, M5, M6, M7 | DP-25 to DP-31 collect the interim constants, conventions, hook points, configuration shape and API sketch for one approval | Fixed (proposals await approval) |
| Template and pipeline accuracy | Analysis codebase M8 to M11; Stage 9 codebase B1, M1 to M6, M8 | Validator gap recorded (TCN-07, TCN-15), DP-27 and OQ-40 for the 0.x API gate, exact entrypoint and build-file content, checklist items 18 to 22 | Fixed and recorded |
| Traceability defects | Analysis codebase M5 to M7; Stage 5 zoom-out M5, M11; Stage 7 structural M2, M3; Stage 9 IR M1, codebase M7 | Dispositions defined, links completed, criterion mapping corrected, generator refuses renumbered criteria | Fixed |
| Wording, terms and measurability | Stage 6 several; Stage 7 style M1 to M7; Stage 9 style M1 to M7 | Terms glossary, one term per concept, measurable criteria, "start-up fails" wording | Fixed or partly fixed |
| Scope and SRS gaps | Analysis codebase M1 to M4; Stage 5 zoom-out M1, M3, M4, M12 | OQ-36 to OQ-38, DP-21 to DP-23, package boundaries, workstream claims corrected | Fixed and recorded |

### Nits

106 Nits. Nits of stages 8 and 9 have one disposition each in the register. Nits of earlier stages were applied in the stage patch where they helped and were not tracked one by one.

## Traceability matrix: raw findings to actions

| Stage | Reviewer | Finding | Severity | Disposition | Action or reason |
|---|---|---|---|---|---|
| Analysis review | egm-zoom-out | [M1](analysis_review_report.md) DP-13 forces a UDP workload token onto external calls | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M2](analysis_review_report.md) DP-09 puts a network call on the request path and has no failure rule | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M3](analysis_review_report.md) DP-15 and DP-16 do not work together as worded | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M4](analysis_review_report.md) DP-08 overstates compliance and leaves administrators with no step-up | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M5](analysis_review_report.md) DP-03 contains no proposal, and the request flow shows an order that cannot hold | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M6](analysis_review_report.md) Principal type has no rule, yet it is marked "Implemented" and has no proposal | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M7](analysis_review_report.md) Package boundaries hide two dependency problems | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M8](analysis_review_report.md) Portability is analysed for inbound tokens only | Major | Fixed | patch1 |
| Analysis review | egm-zoom-out | [M9](analysis_review_report.md) DP-18 leaves background work in user context undefined | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M1](analysis_review_report.md) Test issuer against the single-issuer and no-issuing rules | Major | Fixed and recorded | DP-22 (test issuer only through `Auth.TestIssuer`); OQ-36 |
| Analysis review | egm-codebase-details | [M2](analysis_review_report.md) Identity pool of workloads and external systems | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M3](analysis_review_report.md) Role changes that bypass the event publisher | Major | Recorded as open question | OQ-37 |
| Analysis review | egm-codebase-details | [M4](analysis_review_report.md) A governance "disable" has no lasting enforcement point | Major | Recorded as open question | OQ-38 |
| Analysis review | egm-codebase-details | [M5](analysis_review_report.md) Must requirements that depend on Should requirements | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M6](analysis_review_report.md) Dispositions are undefined and inconsistent | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M7](analysis_review_report.md) Open-question links are incomplete | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M8](analysis_review_report.md) The validator contradicts the template's versioning and release rules, and this is not recorded | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M9](analysis_review_report.md) TPL-09 overstates what is enforced | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M10](analysis_review_report.md) Mandatory instructions are labelled as recommendations | Major | Fixed | patch1 |
| Analysis review | egm-codebase-details | [M11](analysis_review_report.md) The template's Git state is missing | Major | Fixed | patch1 |
| Stage 5 | egm-zoom-out | [B1](zoom_out_report.md) The inbound model does not fit BFFs, which the SRS names as SDK consumers | Blocker | Recorded as open question with interim rule | OQ-39, CF-31, R-13; a BFF uses `AddUdpAuthCore` only until answered |
| Stage 5 | egm-zoom-out | [M1](zoom_out_report.md) The "channel client" result has no place in the principal contract | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M2](zoom_out_report.md) Nobody owns refusing the acting-for header on endpoints without a permission, and the M3 pilot ignores the... | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M3](zoom_out_report.md) `Auth.TestIssuer` has no defined function, so the SEC-003 guard can be bypassed | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M4](zoom_out_report.md) Possible package cycle between Auth core and the Messaging SDK | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M5](zoom_out_report.md) The specification map is wrong in four places, and "There are no cycles" is false | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M6](zoom_out_report.md) Revocation breaks a service's own cached workload token | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M7](zoom_out_report.md) The health rule can keep new instances out of service and turns one issuer outage into a full outage | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M8](zoom_out_report.md) Custom token acquisition is planned without evaluating the library DR-01 names | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M9](zoom_out_report.md) Comparing `iat` strictly with the event time may refuse new tokens | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M10](zoom_out_report.md) The first release waits for every external contract, including a feature that is off by default | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M11](zoom_out_report.md) Two Must requirements became Should, and three stories are not linked to the release | Major | Fixed | patch2 |
| Stage 5 | egm-zoom-out | [M12](zoom_out_report.md) "Four workstreams can run at the same time after phase 1" is not true | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M1](zoom_out_report.md) The acting-for context is dropped on downstream calls | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M2](zoom_out_report.md) Background on-behalf-of calls are refused in order to limit token exposure | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M3](zoom_out_report.md) The revocation lag signal misses the cases it must detect | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M4](zoom_out_report.md) Revocation distribution is treated as either/or, and the chosen option is equally unconfirmed | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M5](zoom_out_report.md) Cache loss moves the full load to the resolver | Major | Fixed | patch2 |
| Stage 5 | egm-inventive-catalyst | [M6](zoom_out_report.md) Privileged access with low assurance: 403 or 401 is not the only choice | Major | Fixed | patch2 |
| Stage 6 | egm-comprehension | [M1](comprehension_report.md) The preview release is gated in contradictory ways | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M2](comprehension_report.md) The milestone promise contradicts the phase Definition of Done | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M3](comprehension_report.md) Phase 3 has an exit criterion that cannot be met | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M4](comprehension_report.md) The parallel-work statement contradicts the phase gates | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M5](comprehension_report.md) The refusal of unchecked acting-for headers has no position in the decision order | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M6](comprehension_report.md) The correlation ID source is undefined until a blocked story | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M7](comprehension_report.md) The "health endpoint" exception has no recognition rule | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M8](comprehension_report.md) FR-050 and FR-052 are proven only in a blocked story, so the preview ships without proof of fail-closed... | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M9](comprehension_report.md) TokenIdHash is required, but its source and algorithm are undefined | Major | Fixed | Interim rule of OQ-18 |
| Stage 6 | egm-comprehension | [M10](comprehension_report.md) The default outbound mode contradicts itself across specs | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M11](comprehension_report.md) The on-behalf-of tenant rule is inconsistent within SPEC-AUTH-012 | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M12](comprehension_report.md) The shape of `Auth.TestIssuer` is undefined | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M13](comprehension_report.md) The revocation "recent set" read is not implementable as written | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M14](comprehension_report.md) The stopped-consumer and lag-recovery thresholds are undefined | Major | Fixed | patch3 |
| Stage 6 | egm-comprehension | [M15](comprehension_report.md) "Revocation disabled" is defined two ways | Major | Fixed | patch3 |
| Stage 7 | egm-design | [M1](critic_report.md) The decision order and the "unchecked acting-for header is refused" rule can be bypassed outside SDK markers | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M2](critic_report.md) The order in SPEC-007 §9 is not what ASP.NET Core evaluates by default | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M3](critic_report.md) Dependency failures inside authorization become 403 instead of 503 | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M4](critic_report.md) The interim revocation layout puts back the mutable shared value that DP-09 removed | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M5](critic_report.md) The "must not join an older shared call" rule cannot be implemented as designed | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M6](critic_report.md) Wiring "unhealthy" to readiness hides the 503 contract and fails every instance at once | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M7](critic_report.md) The on-behalf-of interim rule assumes the AKS Workload Identity client is the API's audience app | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M8](critic_report.md) Dropping the workload token on downstream 401 has no limit | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M9](critic_report.md) The access-token check rests on a false premise about ID tokens | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M10](critic_report.md) The BFF exclusion does not say what a BFF host can actually run | Major | Fixed | patch4 |
| Stage 7 | egm-design | [M11](critic_report.md) The approval register contradicts the specs for DP-03 and DP-09 | Major | Fixed | patch4 |
| Stage 7 | egm-structural | [M1](critic_report.md) Risks are thin in every spec (section 24) | Major | Fixed | patch4 |
| Stage 7 | egm-structural | [M2](critic_report.md) "Blocked" vs "Ready" is reported inconsistently | Major | Fixed | patch4 |
| Stage 7 | egm-structural | [M3](critic_report.md) Questions marked "All" are not traced to any spec | Major | Fixed | patch4 |
| Stage 7 | egm-structural | [M4](critic_report.md) The preview release has no anchor in any spec | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M1](critic_report.md) Terms used everywhere but defined nowhere | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M2](critic_report.md) "Stops the service" is ambiguous, and start-up failure is described four ways | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M3](critic_report.md) "May" in normative text in SPEC-AUTH-007 | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M4](critic_report.md) Acceptance criteria and test scenarios use quantities that cannot be measured | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M5](critic_report.md) Edge-case bullets that give no expected result, or read like rules | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M6](critic_report.md) Passive voice and missing actor on actions that need an owner | Major | Fixed | patch4 |
| Stage 7 | egm-style | [M7](critic_report.md) Inconsistent caller-type terms in SPEC-AUTH-007 | Major | Fixed | patch4 |
| Stage 8 | egm-zoom-out | [M1](intermediate_zoom_out_report.md) The preview release still waits for other teams, because of the phase gates | Major | Fixed | US-045 gated by its own story dependencies; phase exit means merged, acceptance tracked separately |
| Stage 8 | egm-zoom-out | [M2](intermediate_zoom_out_report.md) The corrections added decisions that the approval step does not cover | Major | Fixed | DP-25 collects the interim constants; approval covers all proposals |
| Stage 8 | egm-zoom-out | [M3](intermediate_zoom_out_report.md) The health-endpoint interim rule is now a start-up failure that decides how every service is deployed | Major | Fixed | Health endpoint recognised by mapping metadata on any port, with a warning (OQ-08) |
| Stage 8 | egm-zoom-out | [M4](intermediate_zoom_out_report.md) Delegation picked up concurrency machinery that FR-041 (a Should) does not need | Major | Fixed | Shared resolver call removed; resolver pipeline limits parallel calls |
| Stage 8 | egm-zoom-out | [M5](intermediate_zoom_out_report.md) Revocation storage is designed in detail before the Caching SDK contract exists, and the tasks write that... | Major | Fixed | SPEC-AUTH-011 keeps invariants; layout chosen after OQ-16 |
| Stage 9 | egm-implementation-readiness | [M1](implementation_readiness_report.md) Changed acceptance-criteria numbers in SPEC-AUTH-003 put five criteria on the wrong stories, and several... | Major | Fixed | Criteria remapped; AC-007-02 and AC-013-01/02 moved to US-023; US-031 accepts after OQ-02; render04 now refuses a changed criterion ID (acpin.json) |
| Stage 9 | egm-implementation-readiness | [M2](implementation_readiness_report.md) TASK-026 tells the developer to accept a token because of `roles`, which SPEC-AUTH-003 §14 forbids. This... | Major | Fixed | TASK-026 accepts only delegated scope or the positive application marker, and refuses ID-token claims |
| Stage 9 | egm-implementation-readiness | [M3](implementation_readiness_report.md) Engineering conventions (OQ-33) are still open when P1 code starts, so the first tasks must pick test and... | Major | Fixed | DP-26 interim conventions; OQ-33 in TASK-001 and the phase 0 exit |
| Stage 9 | egm-implementation-readiness | [M4](implementation_readiness_report.md) The outbound library decision is made in P4, but a P1 gate already rules out one of the options | Major | Fixed | DP-28: MSAL and Azure.Identity in core; TASK-080 confirms |
| Stage 9 | egm-implementation-readiness | [M5](implementation_readiness_report.md) The configuration contract that service teams will write is not defined | Major | Fixed | DP-30 configuration shape; literal amr and acr values under OQ-17; constants added to DP-25 |
| Stage 9 | egm-implementation-readiness | [M6](implementation_readiness_report.md) Public API signatures are left to the developer | Major | Fixed | DP-31 public API sketch, approved with TASK-002 |
| Stage 9 | egm-implementation-readiness | [M7](implementation_readiness_report.md) How the SDK hooks into the ASP.NET Core authentication pipeline is not decided | Major | Fixed | DP-29 hook points; SPEC-AUTH-003 and TASK-021, TASK-038 refer to it; routing-order check removed |
| Stage 9 | egm-implementation-readiness | [M8](implementation_readiness_report.md) The phase order makes P7, P8 and the first complete release wait for the Delegation Service contracts,... | Major | Partly fixed | P7 entry names stories; US-036 no longer waits for US-023; R-01 names the critical path. No interim header format is invented: OQ-10 stays blocking |
| Stage 9 | egm-implementation-readiness | [M9](implementation_readiness_report.md) The preview promises workload calls, but the interim rule DP-21 refuses every application token until... | Major | Fixed | Limit stated in US-045, SPEC-AUTH-001 and TASK-115 |
| Stage 9 | egm-implementation-readiness | [M10](implementation_readiness_report.md) There is no list of exact files per task, as the standard requires | Major | Partly fixed | Folder layout in DP-26; `Errors` moved to workstream D. Exact files per task wait for the layout decision of OQ-33 |
| Stage 9 | egm-codebase-details | [B1](implementation_readiness_report.md) The API gate conflicts with the "stay at 0.1" rule | Blocker | Fixed and recorded | DP-27 (snapshots only grow before the stable version; base 0.2 for the first complete version); OQ-40 to the template owners |
| Stage 9 | egm-codebase-details | [M1](implementation_readiness_report.md) TASK-009 says "a fourth SDK"; the Auth SDK is the seventh | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M2](implementation_readiness_report.md) TASK-008 is incomplete and cites a README rule that does not exist | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M3](implementation_readiness_report.md) The `Directory.Build.*` contract is under-specified, and no task wires the banned symbols | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M4](implementation_readiness_report.md) On-demand performance and load tests conflict with the template's single test run | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M5](implementation_readiness_report.md) The preview is marked only by text, not by its version, and no task writes that text | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M6](implementation_readiness_report.md) The release does not switch the template reference to a protected tag | Major | Fixed | patch6 |
| Stage 9 | egm-codebase-details | [M7](implementation_readiness_report.md) Four SPEC-AUTH-003 criteria are mapped to the wrong stories (an off-by-one shift) | Major | Fixed | Same defect as implementation-readiness M1 |
| Stage 9 | egm-codebase-details | [M8](implementation_readiness_report.md) The compliance checklist leaves out rules the template enforces | Major | Fixed | patch6 |
| Stage 9 | egm-style | [M1](implementation_readiness_report.md) Text duplicated by the generator in an acceptance criterion | Major | Fixed | patch6 |
| Stage 9 | egm-style | [M2](implementation_readiness_report.md) US-001 acceptance criteria do not cover half of the story | Major | Fixed | patch6 |
| Stage 9 | egm-style | [M3](implementation_readiness_report.md) Story acceptance criteria diverge from the "Specification criteria to prove" under them (repeated pattern) | Major | Fixed | patch6 |
| Stage 9 | egm-style | [M4](implementation_readiness_report.md) One concept has several names (repeated pattern) | Major | Partly fixed | "Decision order", "shared cache", "Depends on" and full requirement IDs fixed. "Represented party" is kept, because the SRS uses it |
| Stage 9 | egm-style | [M5](implementation_readiness_report.md) Phase Definition of Done copied into the wrong phases | Major | Fixed | patch6 |
| Stage 9 | egm-style | [M6](implementation_readiness_report.md) Vague or unmeasurable completion criteria, expected outputs and exit criteria (repeated pattern) | Major | Fixed | All quoted criteria and outputs rewritten |
| Stage 9 | egm-style | [M7](implementation_readiness_report.md) Workstream ownership contradicts itself | Major | Fixed | patch6 |
