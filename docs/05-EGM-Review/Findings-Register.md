# Findings Register

One row for each raw finding of every EGM review stage, with its outcome. Severity follows the EGM scale; the mission scale maps Blocker to Critical, Major to Major and Nit to Minor.

Outcomes:
- **Fixed**: the documents were changed. The note names the change or the patch.
- **Fixed and recorded**: changed, and the open part is an open question.
- **Recorded as open question**: the decision belongs to another owner; an interim rule applies.
- **Partly fixed**: the note says what was not changed and why.
- **Declined with reason**: no change; the note gives the evidence.
- **Applied where useful**: earlier Nits, applied in the stage patch without a record per item.

## Totals

| Outcome | Blocker and Major | All findings |
|---|---|---|
| Applied where useful | 0 | 62 |
| Declined with reason | 0 | 2 |
| Fixed | 99 | 135 |
| Fixed and recorded | 2 | 2 |
| Partly fixed | 3 | 9 |
| Recorded as open question | 2 | 2 |
| Recorded as open question with interim rule | 1 | 1 |

Open Critical findings: **0**. Open Major findings: **0**. The Majors marked "Partly fixed" leave only parts that need a decision by another owner (OQ-10, OQ-33).

## Register

| # | Stage | Reviewer | ID | Severity | Mission severity | Finding | Outcome | Note |
|---|---|---|---|---|---|---|---|---|
| 1 | Analysis review | egm-zoom-out | [M1](Stage-Reports/analysis_review_report.md) | Major | Major | DP-13 forces a UDP workload token onto external calls | Fixed | patch1 |
| 2 | Analysis review | egm-zoom-out | [M2](Stage-Reports/analysis_review_report.md) | Major | Major | DP-09 puts a network call on the request path and has no failure rule | Fixed | patch1 |
| 3 | Analysis review | egm-zoom-out | [M3](Stage-Reports/analysis_review_report.md) | Major | Major | DP-15 and DP-16 do not work together as worded | Fixed | patch1 |
| 4 | Analysis review | egm-zoom-out | [M4](Stage-Reports/analysis_review_report.md) | Major | Major | DP-08 overstates compliance and leaves administrators with no step-up | Fixed | patch1 |
| 5 | Analysis review | egm-zoom-out | [M5](Stage-Reports/analysis_review_report.md) | Major | Major | DP-03 contains no proposal, and the request flow shows an order that cannot hold | Fixed | patch1 |
| 6 | Analysis review | egm-zoom-out | [M6](Stage-Reports/analysis_review_report.md) | Major | Major | Principal type has no rule, yet it is marked "Implemented" and has no proposal | Fixed | patch1 |
| 7 | Analysis review | egm-zoom-out | [M7](Stage-Reports/analysis_review_report.md) | Major | Major | Package boundaries hide two dependency problems | Fixed | patch1 |
| 8 | Analysis review | egm-zoom-out | [M8](Stage-Reports/analysis_review_report.md) | Major | Major | Portability is analysed for inbound tokens only | Fixed | patch1 |
| 9 | Analysis review | egm-zoom-out | [M9](Stage-Reports/analysis_review_report.md) | Major | Major | DP-18 leaves background work in user context undefined | Fixed | patch1 |
| 10 | Analysis review | egm-zoom-out | [N1](Stage-Reports/analysis_review_report.md) | Nit | Minor | WA-01 is justified, but its reason is incomplete | Applied where useful | patch1; earlier nits were not tracked one by one |
| 11 | Analysis review | egm-zoom-out | [N2](Stage-Reports/analysis_review_report.md) | Nit | Minor | DP-07 closes only half of the guard | Applied where useful | patch1; earlier nits were not tracked one by one |
| 12 | Analysis review | egm-zoom-out | [N3](Stage-Reports/analysis_review_report.md) | Nit | Minor | The impact of OQ-05 is undercounted | Applied where useful | patch1; earlier nits were not tracked one by one |
| 13 | Analysis review | egm-zoom-out | [N4](Stage-Reports/analysis_review_report.md) | Nit | Minor | The state table misses the revoked-grant marker | Applied where useful | patch1; earlier nits were not tracked one by one |
| 14 | Analysis review | egm-codebase-details | [M1](Stage-Reports/analysis_review_report.md) | Major | Major | Test issuer against the single-issuer and no-issuing rules | Fixed and recorded | DP-22 (test issuer only through `Auth.TestIssuer`); OQ-36 |
| 15 | Analysis review | egm-codebase-details | [M2](Stage-Reports/analysis_review_report.md) | Major | Major | Identity pool of workloads and external systems | Fixed | patch1 |
| 16 | Analysis review | egm-codebase-details | [M3](Stage-Reports/analysis_review_report.md) | Major | Major | Role changes that bypass the event publisher | Recorded as open question | OQ-37 |
| 17 | Analysis review | egm-codebase-details | [M4](Stage-Reports/analysis_review_report.md) | Major | Major | A governance "disable" has no lasting enforcement point | Recorded as open question | OQ-38 |
| 18 | Analysis review | egm-codebase-details | [M5](Stage-Reports/analysis_review_report.md) | Major | Major | Must requirements that depend on Should requirements | Fixed | patch1 |
| 19 | Analysis review | egm-codebase-details | [M6](Stage-Reports/analysis_review_report.md) | Major | Major | Dispositions are undefined and inconsistent | Fixed | patch1 |
| 20 | Analysis review | egm-codebase-details | [M7](Stage-Reports/analysis_review_report.md) | Major | Major | Open-question links are incomplete | Fixed | patch1 |
| 21 | Analysis review | egm-codebase-details | [M8](Stage-Reports/analysis_review_report.md) | Major | Major | The validator contradicts the template's versioning and release rules, and this is not recorded | Fixed | patch1 |
| 22 | Analysis review | egm-codebase-details | [M9](Stage-Reports/analysis_review_report.md) | Major | Major | TPL-09 overstates what is enforced | Fixed | patch1 |
| 23 | Analysis review | egm-codebase-details | [M10](Stage-Reports/analysis_review_report.md) | Major | Major | Mandatory instructions are labelled as recommendations | Fixed | patch1 |
| 24 | Analysis review | egm-codebase-details | [M11](Stage-Reports/analysis_review_report.md) | Major | Major | The template's Git state is missing | Fixed | patch1 |
| 25 | Analysis review | egm-codebase-details | [N1](Stage-Reports/analysis_review_report.md) | Nit | Minor | Register, verbatim claim | Applied where useful | patch1; earlier nits were not tracked one by one |
| 26 | Analysis review | egm-codebase-details | [N2](Stage-Reports/analysis_review_report.md) | Nit | Minor | Register, DR-04 and DR-05 are shortened without saying so | Applied where useful | patch1; earlier nits were not tracked one by one |
| 27 | Analysis review | egm-codebase-details | [N3](Stage-Reports/analysis_review_report.md) | Nit | Minor | CF-06 cites only Figure 6 | Applied where useful | patch1; earlier nits were not tracked one by one |
| 28 | Analysis review | egm-codebase-details | [N4](Stage-Reports/analysis_review_report.md) | Nit | Minor | Figure 7 conflict not recorded | Applied where useful | patch1; earlier nits were not tracked one by one |
| 29 | Analysis review | egm-codebase-details | [N5](Stage-Reports/analysis_review_report.md) | Nit | Minor | Stale names in figures not recorded | Applied where useful | patch1; earlier nits were not tracked one by one |
| 30 | Analysis review | egm-codebase-details | [N6](Stage-Reports/analysis_review_report.md) | Nit | Minor | Missing settings not recorded | Applied where useful | patch1; earlier nits were not tracked one by one |
| 31 | Analysis review | egm-codebase-details | [N7](Stage-Reports/analysis_review_report.md) | Nit | Minor | Delegation defaults can stop start-up | Applied where useful | patch1; earlier nits were not tracked one by one |
| 32 | Analysis review | egm-codebase-details | [N8](Stage-Reports/analysis_review_report.md) | Nit | Minor | Matrix, SS-IAM-FR-060 | Applied where useful | patch1; earlier nits were not tracked one by one |
| 33 | Analysis review | egm-codebase-details | [N9](Stage-Reports/analysis_review_report.md) | Nit | Minor | Template analysis wording | Applied where useful | patch1; earlier nits were not tracked one by one |
| 34 | Analysis review | egm-codebase-details | [N10](Stage-Reports/analysis_review_report.md) | Nit | Minor | Label precision | Applied where useful | patch1; earlier nits were not tracked one by one |
| 35 | Stage 5 | egm-zoom-out | [B1](Stage-Reports/zoom_out_report.md) | Blocker | Critical | The inbound model does not fit BFFs, which the SRS names as SDK consumers | Recorded as open question with interim rule | OQ-39, CF-31, R-13; a BFF uses `AddUdpAuthCore` only until answered |
| 36 | Stage 5 | egm-zoom-out | [M1](Stage-Reports/zoom_out_report.md) | Major | Major | The "channel client" result has no place in the principal contract | Fixed | patch2 |
| 37 | Stage 5 | egm-zoom-out | [M2](Stage-Reports/zoom_out_report.md) | Major | Major | Nobody owns refusing the acting-for header on endpoints without a permission, and the M3 pilot ignores the... | Fixed | patch2 |
| 38 | Stage 5 | egm-zoom-out | [M3](Stage-Reports/zoom_out_report.md) | Major | Major | `Auth.TestIssuer` has no defined function, so the SEC-003 guard can be bypassed | Fixed | patch2 |
| 39 | Stage 5 | egm-zoom-out | [M4](Stage-Reports/zoom_out_report.md) | Major | Major | Possible package cycle between Auth core and the Messaging SDK | Fixed | patch2 |
| 40 | Stage 5 | egm-zoom-out | [M5](Stage-Reports/zoom_out_report.md) | Major | Major | The specification map is wrong in four places, and "There are no cycles" is false | Fixed | patch2 |
| 41 | Stage 5 | egm-zoom-out | [M6](Stage-Reports/zoom_out_report.md) | Major | Major | Revocation breaks a service's own cached workload token | Fixed | patch2 |
| 42 | Stage 5 | egm-zoom-out | [M7](Stage-Reports/zoom_out_report.md) | Major | Major | The health rule can keep new instances out of service and turns one issuer outage into a full outage | Fixed | patch2 |
| 43 | Stage 5 | egm-zoom-out | [M8](Stage-Reports/zoom_out_report.md) | Major | Major | Custom token acquisition is planned without evaluating the library DR-01 names | Fixed | patch2 |
| 44 | Stage 5 | egm-zoom-out | [M9](Stage-Reports/zoom_out_report.md) | Major | Major | Comparing `iat` strictly with the event time may refuse new tokens | Fixed | patch2 |
| 45 | Stage 5 | egm-zoom-out | [M10](Stage-Reports/zoom_out_report.md) | Major | Major | The first release waits for every external contract, including a feature that is off by default | Fixed | patch2 |
| 46 | Stage 5 | egm-zoom-out | [M11](Stage-Reports/zoom_out_report.md) | Major | Major | Two Must requirements became Should, and three stories are not linked to the release | Fixed | patch2 |
| 47 | Stage 5 | egm-zoom-out | [M12](Stage-Reports/zoom_out_report.md) | Major | Major | "Four workstreams can run at the same time after phase 1" is not true | Fixed | patch2 |
| 48 | Stage 5 | egm-zoom-out | [N1](Stage-Reports/zoom_out_report.md) | Nit | Minor | Epic cycles (Epic-Dependency-Map) | Applied where useful | patch2; earlier nits were not tracked one by one |
| 49 | Stage 5 | egm-zoom-out | [N2](Stage-Reports/zoom_out_report.md) | Nit | Minor | US-016 comes too late | Applied where useful | patch2; earlier nits were not tracked one by one |
| 50 | Stage 5 | egm-zoom-out | [N3](Stage-Reports/zoom_out_report.md) | Nit | Minor | Performance proof comes last (US-042, P8) | Applied where useful | patch2; earlier nits were not tracked one by one |
| 51 | Stage 5 | egm-zoom-out | [N4](Stage-Reports/zoom_out_report.md) | Nit | Minor | SPEC-003 §9 diagram | Applied where useful | patch2; earlier nits were not tracked one by one |
| 52 | Stage 5 | egm-zoom-out | [N5](Stage-Reports/zoom_out_report.md) | Nit | Minor | Detail too early | Applied where useful | patch2; earlier nits were not tracked one by one |
| 53 | Stage 5 | egm-zoom-out | [N6](Stage-Reports/zoom_out_report.md) | Nit | Minor | `Auth.Delegation.CacheSeconds` = 0 stops the service | Applied where useful | patch2; earlier nits were not tracked one by one |
| 54 | Stage 5 | egm-zoom-out | [N7](Stage-Reports/zoom_out_report.md) | Nit | Minor | DP-09 needs the Caching SDK to list a whole set | Applied where useful | patch2; earlier nits were not tracked one by one |
| 55 | Stage 5 | egm-inventive-catalyst | [M1](Stage-Reports/zoom_out_report.md) | Major | Major | The acting-for context is dropped on downstream calls | Fixed | patch2 |
| 56 | Stage 5 | egm-inventive-catalyst | [M2](Stage-Reports/zoom_out_report.md) | Major | Major | Background on-behalf-of calls are refused in order to limit token exposure | Fixed | patch2 |
| 57 | Stage 5 | egm-inventive-catalyst | [M3](Stage-Reports/zoom_out_report.md) | Major | Major | The revocation lag signal misses the cases it must detect | Fixed | patch2 |
| 58 | Stage 5 | egm-inventive-catalyst | [M4](Stage-Reports/zoom_out_report.md) | Major | Major | Revocation distribution is treated as either/or, and the chosen option is equally unconfirmed | Fixed | patch2 |
| 59 | Stage 5 | egm-inventive-catalyst | [M5](Stage-Reports/zoom_out_report.md) | Major | Major | Cache loss moves the full load to the resolver | Fixed | patch2 |
| 60 | Stage 5 | egm-inventive-catalyst | [M6](Stage-Reports/zoom_out_report.md) | Major | Major | Privileged access with low assurance: 403 or 401 is not the only choice | Fixed | patch2 |
| 61 | Stage 5 | egm-inventive-catalyst | [N1](Stage-Reports/zoom_out_report.md) | Nit | Minor | A new instance with no revocation data starts serving at once | Applied where useful | patch2; earlier nits were not tracked one by one |
| 62 | Stage 5 | egm-inventive-catalyst | [N1](Stage-Reports/zoom_out_report.md) | Nit | Minor | Scope | Applied where useful | patch2; earlier nits were not tracked one by one |
| 63 | Stage 5 | egm-inventive-catalyst | [N2](Stage-Reports/zoom_out_report.md) | Nit | Minor | False compromise | Applied where useful | patch2; earlier nits were not tracked one by one |
| 64 | Stage 5 | egm-inventive-catalyst | [N3](Stage-Reports/zoom_out_report.md) | Nit | Minor | Resolution (Beforehand Cushioning) | Applied where useful | patch2; earlier nits were not tracked one by one |
| 65 | Stage 5 | egm-inventive-catalyst | [N4](Stage-Reports/zoom_out_report.md) | Nit | Minor | Secondary liabilities | Applied where useful | patch2; earlier nits were not tracked one by one |
| 66 | Stage 5 | egm-inventive-catalyst | [N2](Stage-Reports/zoom_out_report.md) | Nit | Minor | "One token call per client" is wrong for on-behalf-of | Applied where useful | patch2; earlier nits were not tracked one by one |
| 67 | Stage 5 | egm-inventive-catalyst | [N5](Stage-Reports/zoom_out_report.md) | Nit | Minor | Scope | Applied where useful | patch2; earlier nits were not tracked one by one |
| 68 | Stage 5 | egm-inventive-catalyst | [N6](Stage-Reports/zoom_out_report.md) | Nit | Minor | Secondary liability | Applied where useful | patch2; earlier nits were not tracked one by one |
| 69 | Stage 6 | egm-comprehension | [M1](Stage-Reports/comprehension_report.md) | Major | Major | The preview release is gated in contradictory ways | Fixed | patch3 |
| 70 | Stage 6 | egm-comprehension | [M2](Stage-Reports/comprehension_report.md) | Major | Major | The milestone promise contradicts the phase Definition of Done | Fixed | patch3 |
| 71 | Stage 6 | egm-comprehension | [M3](Stage-Reports/comprehension_report.md) | Major | Major | Phase 3 has an exit criterion that cannot be met | Fixed | patch3 |
| 72 | Stage 6 | egm-comprehension | [M4](Stage-Reports/comprehension_report.md) | Major | Major | The parallel-work statement contradicts the phase gates | Fixed | patch3 |
| 73 | Stage 6 | egm-comprehension | [M5](Stage-Reports/comprehension_report.md) | Major | Major | The refusal of unchecked acting-for headers has no position in the decision order | Fixed | patch3 |
| 74 | Stage 6 | egm-comprehension | [M6](Stage-Reports/comprehension_report.md) | Major | Major | The correlation ID source is undefined until a blocked story | Fixed | patch3 |
| 75 | Stage 6 | egm-comprehension | [M7](Stage-Reports/comprehension_report.md) | Major | Major | The "health endpoint" exception has no recognition rule | Fixed | patch3 |
| 76 | Stage 6 | egm-comprehension | [M8](Stage-Reports/comprehension_report.md) | Major | Major | FR-050 and FR-052 are proven only in a blocked story, so the preview ships without proof of fail-closed... | Fixed | patch3 |
| 77 | Stage 6 | egm-comprehension | [M9](Stage-Reports/comprehension_report.md) | Major | Major | TokenIdHash is required, but its source and algorithm are undefined | Fixed | Interim rule of OQ-18 |
| 78 | Stage 6 | egm-comprehension | [M10](Stage-Reports/comprehension_report.md) | Major | Major | The default outbound mode contradicts itself across specs | Fixed | patch3 |
| 79 | Stage 6 | egm-comprehension | [M11](Stage-Reports/comprehension_report.md) | Major | Major | The on-behalf-of tenant rule is inconsistent within SPEC-AUTH-012 | Fixed | patch3 |
| 80 | Stage 6 | egm-comprehension | [M12](Stage-Reports/comprehension_report.md) | Major | Major | The shape of `Auth.TestIssuer` is undefined | Fixed | patch3 |
| 81 | Stage 6 | egm-comprehension | [M13](Stage-Reports/comprehension_report.md) | Major | Major | The revocation "recent set" read is not implementable as written | Fixed | patch3 |
| 82 | Stage 6 | egm-comprehension | [M14](Stage-Reports/comprehension_report.md) | Major | Major | The stopped-consumer and lag-recovery thresholds are undefined | Fixed | patch3 |
| 83 | Stage 6 | egm-comprehension | [M15](Stage-Reports/comprehension_report.md) | Major | Major | "Revocation disabled" is defined two ways | Fixed | patch3 |
| 84 | Stage 6 | egm-comprehension | [N1](Stage-Reports/comprehension_report.md) | Nit | Minor | Undefined project terms | Applied where useful | patch3; earlier nits were not tracked one by one |
| 85 | Stage 6 | egm-comprehension | [N2](Stage-Reports/comprehension_report.md) | Nit | Minor | Package location conflict | Applied where useful | patch3; earlier nits were not tracked one by one |
| 86 | Stage 6 | egm-comprehension | [N3](Stage-Reports/comprehension_report.md) | Nit | Minor | Interim rule ignored | Applied where useful | patch3; earlier nits were not tracked one by one |
| 87 | Stage 6 | egm-comprehension | [N4](Stage-Reports/comprehension_report.md) | Nit | Minor | Wrong spec references | Applied where useful | patch3; earlier nits were not tracked one by one |
| 88 | Stage 6 | egm-comprehension | [N5](Stage-Reports/comprehension_report.md) | Nit | Minor | Unspecified extension point | Applied where useful | patch3; earlier nits were not tracked one by one |
| 89 | Stage 6 | egm-comprehension | [N6](Stage-Reports/comprehension_report.md) | Nit | Minor | Puzzling readiness entries | Applied where useful | patch3; earlier nits were not tracked one by one |
| 90 | Stage 6 | egm-comprehension | [N7](Stage-Reports/comprehension_report.md) | Nit | Minor | Borderline AC wording | Applied where useful | patch3; earlier nits were not tracked one by one |
| 91 | Stage 6 | egm-comprehension | [N8](Stage-Reports/comprehension_report.md) | Nit | Minor | Unrelated open decision | Applied where useful | patch3; earlier nits were not tracked one by one |
| 92 | Stage 6 | egm-comprehension | [N9](Stage-Reports/comprehension_report.md) | Nit | Minor | Ordering | Applied where useful | patch3; earlier nits were not tracked one by one |
| 93 | Stage 6 | egm-comprehension | [N10](Stage-Reports/comprehension_report.md) | Nit | Minor | Entry criterion vs DoD | Applied where useful | patch3; earlier nits were not tracked one by one |
| 94 | Stage 7 | egm-design | [M1](Stage-Reports/critic_report.md) | Major | Major | The decision order and the "unchecked acting-for header is refused" rule can be bypassed outside SDK markers | Fixed | patch4 |
| 95 | Stage 7 | egm-design | [M2](Stage-Reports/critic_report.md) | Major | Major | The order in SPEC-007 §9 is not what ASP.NET Core evaluates by default | Fixed | patch4 |
| 96 | Stage 7 | egm-design | [M3](Stage-Reports/critic_report.md) | Major | Major | Dependency failures inside authorization become 403 instead of 503 | Fixed | patch4 |
| 97 | Stage 7 | egm-design | [M4](Stage-Reports/critic_report.md) | Major | Major | The interim revocation layout puts back the mutable shared value that DP-09 removed | Fixed | patch4 |
| 98 | Stage 7 | egm-design | [M5](Stage-Reports/critic_report.md) | Major | Major | The "must not join an older shared call" rule cannot be implemented as designed | Fixed | patch4 |
| 99 | Stage 7 | egm-design | [M6](Stage-Reports/critic_report.md) | Major | Major | Wiring "unhealthy" to readiness hides the 503 contract and fails every instance at once | Fixed | patch4 |
| 100 | Stage 7 | egm-design | [M7](Stage-Reports/critic_report.md) | Major | Major | The on-behalf-of interim rule assumes the AKS Workload Identity client is the API's audience app | Fixed | patch4 |
| 101 | Stage 7 | egm-design | [M8](Stage-Reports/critic_report.md) | Major | Major | Dropping the workload token on downstream 401 has no limit | Fixed | patch4 |
| 102 | Stage 7 | egm-design | [M9](Stage-Reports/critic_report.md) | Major | Major | The access-token check rests on a false premise about ID tokens | Fixed | patch4 |
| 103 | Stage 7 | egm-design | [M10](Stage-Reports/critic_report.md) | Major | Major | The BFF exclusion does not say what a BFF host can actually run | Fixed | patch4 |
| 104 | Stage 7 | egm-design | [M11](Stage-Reports/critic_report.md) | Major | Major | The approval register contradicts the specs for DP-03 and DP-09 | Fixed | patch4 |
| 105 | Stage 7 | egm-design | [N1](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-008 §11/§16 and DP-11 never name the marker key. DelegationRevoked carries only "Grant identifier,... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 106 | Stage 7 | egm-design | [N2](Stage-Reports/critic_report.md) | Nit | Minor | Marker lifetime "twice `CacheSeconds`" (SPEC-008 §16) is safe only if `CacheSeconds` exceeds the longest... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 107 | Stage 7 | egm-design | [N3](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-008 does not say when a DelegationRevoked message is completed. Copy SPEC-011's rule: complete it... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 108 | Stage 7 | egm-design | [N4](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-011 §8/§16 rely on "not completed, comes again", which is queue semantics. The transport is not... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 109 | Stage 7 | egm-design | [N5](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-012 §8 uses "Microsoft.Identity.Web or MSAL" in the core package, while Architecture-Analysis §4... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 110 | Stage 7 | egm-design | [N6](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-009 §16 "scheduled job … returns the service's own identity as System (proposal)" is a design... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 111 | Stage 7 | egm-design | [N7](Stage-Reports/critic_report.md) | Nit | Minor | SPEC-008's header check on anonymous health endpoints is not specified. State whether the header is... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 112 | Stage 7 | egm-structural | [M1](Stage-Reports/critic_report.md) | Major | Major | Risks are thin in every spec (section 24) | Fixed | patch4 |
| 113 | Stage 7 | egm-structural | [M2](Stage-Reports/critic_report.md) | Major | Major | "Blocked" vs "Ready" is reported inconsistently | Fixed | patch4 |
| 114 | Stage 7 | egm-structural | [M3](Stage-Reports/critic_report.md) | Major | Major | Questions marked "All" are not traced to any spec | Fixed | patch4 |
| 115 | Stage 7 | egm-structural | [M4](Stage-Reports/critic_report.md) | Major | Major | The preview release has no anchor in any spec | Fixed | patch4 |
| 116 | Stage 7 | egm-structural | [N5](Stage-Reports/critic_report.md) | Nit | Minor | Bold bullets | Applied where useful | patch4; earlier nits were not tracked one by one |
| 117 | Stage 7 | egm-structural | [N6](Stage-Reports/critic_report.md) | Nit | Minor | Missing "Needs" entries | Applied where useful | patch4; earlier nits were not tracked one by one |
| 118 | Stage 7 | egm-structural | [N7](Stage-Reports/critic_report.md) | Nit | Minor | AC numbering | Applied where useful | patch4; earlier nits were not tracked one by one |
| 119 | Stage 7 | egm-structural | [N8](Stage-Reports/critic_report.md) | Nit | Minor | Section 22 "Design proposals used" follows no clear rule | Applied where useful | patch4; earlier nits were not tracked one by one |
| 120 | Stage 7 | egm-structural | [N9](Stage-Reports/critic_report.md) | Nit | Minor | ID families not explained | Applied where useful | patch4; earlier nits were not tracked one by one |
| 121 | Stage 7 | egm-structural | [N10](Stage-Reports/critic_report.md) | Nit | Minor | Goals and non-goals | Applied where useful | patch4; earlier nits were not tracked one by one |
| 122 | Stage 7 | egm-structural | [N11](Stage-Reports/critic_report.md) | Nit | Minor | Alternatives are present in all 15 specs, but often thin | Applied where useful | patch4; earlier nits were not tracked one by one |
| 123 | Stage 7 | egm-style | [M1](Stage-Reports/critic_report.md) | Major | Major | Terms used everywhere but defined nowhere | Fixed | patch4 |
| 124 | Stage 7 | egm-style | [M2](Stage-Reports/critic_report.md) | Major | Major | "Stops the service" is ambiguous, and start-up failure is described four ways | Fixed | patch4 |
| 125 | Stage 7 | egm-style | [M3](Stage-Reports/critic_report.md) | Major | Major | "May" in normative text in SPEC-AUTH-007 | Fixed | patch4 |
| 126 | Stage 7 | egm-style | [M4](Stage-Reports/critic_report.md) | Major | Major | Acceptance criteria and test scenarios use quantities that cannot be measured | Fixed | patch4 |
| 127 | Stage 7 | egm-style | [M5](Stage-Reports/critic_report.md) | Major | Major | Edge-case bullets that give no expected result, or read like rules | Fixed | patch4 |
| 128 | Stage 7 | egm-style | [M6](Stage-Reports/critic_report.md) | Major | Major | Passive voice and missing actor on actions that need an owner | Fixed | patch4 |
| 129 | Stage 7 | egm-style | [M7](Stage-Reports/critic_report.md) | Major | Major | Inconsistent caller-type terms in SPEC-AUTH-007 | Fixed | patch4 |
| 130 | Stage 7 | egm-style | [N1](Stage-Reports/critic_report.md) | Nit | Minor | Vague or informal wording in Purpose and Business Context | Applied where useful | patch4; earlier nits were not tracked one by one |
| 131 | Stage 7 | egm-style | [N2](Stage-Reports/critic_report.md) | Nit | Minor | Unverified claims | Applied where useful | patch4; earlier nits were not tracked one by one |
| 132 | Stage 7 | egm-style | [N3](Stage-Reports/critic_report.md) | Nit | Minor | Informal verbs | Applied where useful | patch4; earlier nits were not tracked one by one |
| 133 | Stage 7 | egm-style | [N4](Stage-Reports/critic_report.md) | Nit | Minor | Hard-to-read negative rule in 002 §14: "Negative or zero time values, except clock skew 0 and delegation... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 134 | Stage 7 | egm-style | [N5](Stage-Reports/critic_report.md) | Nit | Minor | Table readability | Applied where useful | patch4; earlier nits were not tracked one by one |
| 135 | Stage 7 | egm-style | [N6](Stage-Reports/critic_report.md) | Nit | Minor | Sentence stacking in 008 §8, Header check row: "Runs for every endpoint, also without a permission marker,... | Applied where useful | patch4; earlier nits were not tracked one by one |
| 136 | Stage 7 | egm-style | [N7](Stage-Reports/critic_report.md) | Nit | Minor | Mixed reference forms | Applied where useful | patch4; earlier nits were not tracked one by one |
| 137 | Stage 7 | egm-style | [N8](Stage-Reports/critic_report.md) | Nit | Minor | Index wording | Applied where useful | patch4; earlier nits were not tracked one by one |
| 138 | Stage 7 | egm-style | [N9](Stage-Reports/critic_report.md) | Nit | Minor | Redundancy | Applied where useful | patch4; earlier nits were not tracked one by one |
| 139 | Stage 8 | egm-zoom-out | [M1](Stage-Reports/intermediate_zoom_out_report.md) | Major | Major | The preview release still waits for other teams, because of the phase gates | Fixed | US-045 gated by its own story dependencies; phase exit means merged, acceptance tracked separately |
| 140 | Stage 8 | egm-zoom-out | [M2](Stage-Reports/intermediate_zoom_out_report.md) | Major | Major | The corrections added decisions that the approval step does not cover | Fixed | DP-25 collects the interim constants; approval covers all proposals |
| 141 | Stage 8 | egm-zoom-out | [M3](Stage-Reports/intermediate_zoom_out_report.md) | Major | Major | The health-endpoint interim rule is now a start-up failure that decides how every service is deployed | Fixed | Health endpoint recognised by mapping metadata on any port, with a warning (OQ-08) |
| 142 | Stage 8 | egm-zoom-out | [M4](Stage-Reports/intermediate_zoom_out_report.md) | Major | Major | Delegation picked up concurrency machinery that FR-041 (a Should) does not need | Fixed | Shared resolver call removed; resolver pipeline limits parallel calls |
| 143 | Stage 8 | egm-zoom-out | [M5](Stage-Reports/intermediate_zoom_out_report.md) | Major | Major | Revocation storage is designed in detail before the Caching SDK contract exists, and the tasks write that... | Fixed | SPEC-AUTH-011 keeps invariants; layout chosen after OQ-16 |
| 144 | Stage 8 | egm-zoom-out | [N1](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | Phase Definitions of Done | Fixed | patch5 (N1 completed in patch6) |
| 145 | Stage 8 | egm-zoom-out | [N2](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | Epic cycle is back | Fixed | patch5 |
| 146 | Stage 8 | egm-zoom-out | [N3](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | DP-24 is introduced in the wrong phase | Fixed | patch5 |
| 147 | Stage 8 | egm-zoom-out | [N4](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | Out-of-date marker lifetime | Fixed | patch5 |
| 148 | Stage 8 | egm-zoom-out | [N5](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | SPEC-008 §24 risk row | Fixed | patch5 |
| 149 | Stage 8 | egm-zoom-out | [N6](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | Broken list in SPEC-AUTH-002 §5 | Fixed | patch5 |
| 150 | Stage 8 | egm-zoom-out | [N7](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | "Blocked by OQ-39" | Fixed | patch5 |
| 151 | Stage 8 | egm-zoom-out | [N8](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | On-behalf-of audience check | Fixed | patch5 |
| 152 | Stage 8 | egm-zoom-out | [N9](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | The start-up check on non-SDK authorization metadata | Fixed | patch5 |
| 153 | Stage 8 | egm-zoom-out | [N10](Stage-Reports/intermediate_zoom_out_report.md) | Nit | Minor | TokenIdHash | Declined with reason | SRS 12.2 lists TokenIdHash among the required principal fields; the page was checked. The refusal stays |
| 154 | Stage 9 | egm-implementation-readiness | [M1](Stage-Reports/implementation_readiness_report.md) | Major | Major | Changed acceptance-criteria numbers in SPEC-AUTH-003 put five criteria on the wrong stories, and several... | Fixed | Criteria remapped; AC-007-02 and AC-013-01/02 moved to US-023; US-031 accepts after OQ-02; render04 now refuses a changed criterion ID (acpin.json) |
| 155 | Stage 9 | egm-implementation-readiness | [M2](Stage-Reports/implementation_readiness_report.md) | Major | Major | TASK-026 tells the developer to accept a token because of `roles`, which SPEC-AUTH-003 §14 forbids. This... | Fixed | TASK-026 accepts only delegated scope or the positive application marker, and refuses ID-token claims |
| 156 | Stage 9 | egm-implementation-readiness | [M3](Stage-Reports/implementation_readiness_report.md) | Major | Major | Engineering conventions (OQ-33) are still open when P1 code starts, so the first tasks must pick test and... | Fixed | DP-26 interim conventions; OQ-33 in TASK-001 and the phase 0 exit |
| 157 | Stage 9 | egm-implementation-readiness | [M4](Stage-Reports/implementation_readiness_report.md) | Major | Major | The outbound library decision is made in P4, but a P1 gate already rules out one of the options | Fixed | DP-28: MSAL and Azure.Identity in core; TASK-080 confirms |
| 158 | Stage 9 | egm-implementation-readiness | [M5](Stage-Reports/implementation_readiness_report.md) | Major | Major | The configuration contract that service teams will write is not defined | Fixed | DP-30 configuration shape; literal amr and acr values under OQ-17; constants added to DP-25 |
| 159 | Stage 9 | egm-implementation-readiness | [M6](Stage-Reports/implementation_readiness_report.md) | Major | Major | Public API signatures are left to the developer | Fixed | DP-31 public API sketch, approved with TASK-002 |
| 160 | Stage 9 | egm-implementation-readiness | [M7](Stage-Reports/implementation_readiness_report.md) | Major | Major | How the SDK hooks into the ASP.NET Core authentication pipeline is not decided | Fixed | DP-29 hook points; SPEC-AUTH-003 and TASK-021, TASK-038 refer to it; routing-order check removed |
| 161 | Stage 9 | egm-implementation-readiness | [M8](Stage-Reports/implementation_readiness_report.md) | Major | Major | The phase order makes P7, P8 and the first complete release wait for the Delegation Service contracts,... | Partly fixed | P7 entry names stories; US-036 no longer waits for US-023; R-01 names the critical path. No interim header format is invented: OQ-10 stays blocking |
| 162 | Stage 9 | egm-implementation-readiness | [M9](Stage-Reports/implementation_readiness_report.md) | Major | Major | The preview promises workload calls, but the interim rule DP-21 refuses every application token until... | Fixed | Limit stated in US-045, SPEC-AUTH-001 and TASK-115 |
| 163 | Stage 9 | egm-implementation-readiness | [M10](Stage-Reports/implementation_readiness_report.md) | Major | Major | There is no list of exact files per task, as the standard requires | Partly fixed | Folder layout in DP-26; `Errors` moved to workstream D. Exact files per task wait for the layout decision of OQ-33 |
| 164 | Stage 9 | egm-implementation-readiness | [N1](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | US-001 criterion 2 | Fixed | patch6 |
| 165 | Stage 9 | egm-implementation-readiness | [N2](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Copied question fields | Declined with reason | The question lists are derived from the specifications a story cites. They give context, not work |
| 166 | Stage 9 | egm-implementation-readiness | [N3](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-001 step 2 | Fixed | patch6 |
| 167 | Stage 9 | egm-implementation-readiness | [N4](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-002 step 3 | Fixed | patch6 |
| 168 | Stage 9 | egm-implementation-readiness | [N5](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Phase definitions of done | Fixed | patch6 |
| 169 | Stage 9 | egm-implementation-readiness | [N6](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | P7 open decisions | Fixed | patch6 |
| 170 | Stage 9 | egm-implementation-readiness | [N7](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-022 | Fixed | patch6 |
| 171 | Stage 9 | egm-implementation-readiness | [N8](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-032 step 5 | Fixed | patch6 |
| 172 | Stage 9 | egm-implementation-readiness | [N9](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-087 step 2 | Fixed | patch6 |
| 173 | Stage 9 | egm-implementation-readiness | [N10](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-053 step 4 | Fixed | patch6 |
| 174 | Stage 9 | egm-implementation-readiness | [N11](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-055 | Fixed | patch6 |
| 175 | Stage 9 | egm-implementation-readiness | [N12](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-113 | Fixed | patch6 |
| 176 | Stage 9 | egm-implementation-readiness | [N13](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-028 step 3, [LIB] | Fixed | patch6 |
| 177 | Stage 9 | egm-implementation-readiness | [N14](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-083 step 5 | Fixed | patch6 |
| 178 | Stage 9 | egm-implementation-readiness | [N15](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-081 | Fixed | patch6 |
| 179 | Stage 9 | egm-codebase-details | [B1](Stage-Reports/implementation_readiness_report.md) | Blocker | Critical | The API gate conflicts with the "stay at 0.1" rule | Fixed and recorded | DP-27 (snapshots only grow before the stable version; base 0.2 for the first complete version); OQ-40 to the template owners |
| 180 | Stage 9 | egm-codebase-details | [M1](Stage-Reports/implementation_readiness_report.md) | Major | Major | TASK-009 says "a fourth SDK"; the Auth SDK is the seventh | Fixed | patch6 |
| 181 | Stage 9 | egm-codebase-details | [M2](Stage-Reports/implementation_readiness_report.md) | Major | Major | TASK-008 is incomplete and cites a README rule that does not exist | Fixed | patch6 |
| 182 | Stage 9 | egm-codebase-details | [M3](Stage-Reports/implementation_readiness_report.md) | Major | Major | The `Directory.Build.*` contract is under-specified, and no task wires the banned symbols | Fixed | patch6 |
| 183 | Stage 9 | egm-codebase-details | [M4](Stage-Reports/implementation_readiness_report.md) | Major | Major | On-demand performance and load tests conflict with the template's single test run | Fixed | patch6 |
| 184 | Stage 9 | egm-codebase-details | [M5](Stage-Reports/implementation_readiness_report.md) | Major | Major | The preview is marked only by text, not by its version, and no task writes that text | Fixed | patch6 |
| 185 | Stage 9 | egm-codebase-details | [M6](Stage-Reports/implementation_readiness_report.md) | Major | Major | The release does not switch the template reference to a protected tag | Fixed | patch6 |
| 186 | Stage 9 | egm-codebase-details | [M7](Stage-Reports/implementation_readiness_report.md) | Major | Major | Four SPEC-AUTH-003 criteria are mapped to the wrong stories (an off-by-one shift) | Fixed | Same defect as implementation-readiness M1 |
| 187 | Stage 9 | egm-codebase-details | [M8](Stage-Reports/implementation_readiness_report.md) | Major | Major | The compliance checklist leaves out rules the template enforces | Fixed | patch6 |
| 188 | Stage 9 | egm-codebase-details | [N1](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-003 step 3 | Fixed | patch6 |
| 189 | Stage 9 | egm-codebase-details | [N2](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-113 | Fixed | patch6 |
| 190 | Stage 9 | egm-codebase-details | [N3](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Milestones M1 | Fixed | patch6 |
| 191 | Stage 9 | egm-codebase-details | [N4](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Implementation-Phases | Fixed | patch6 |
| 192 | Stage 9 | egm-codebase-details | [N5](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | CSV line 3 | Fixed | patch6 |
| 193 | Stage 9 | egm-codebase-details | [N6](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | SPEC §16 | Fixed | patch6 |
| 194 | Stage 9 | egm-codebase-details | [N7](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | SPEC §12 | Fixed | patch6 |
| 195 | Stage 9 | egm-codebase-details | [N8](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | US-044 | Partly fixed | AC3 now follows the OQ-22 decision. "None directly" is kept: the story has no specification criterion |
| 196 | Stage 9 | egm-codebase-details | [N9](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | TASK-105 | Fixed | patch6 |
| 197 | Stage 9 | egm-codebase-details | [N10](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | SPEC §11 | Fixed | patch6 |
| 198 | Stage 9 | egm-codebase-details | [N11](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Import guide and CSV | Fixed | patch6 |
| 199 | Stage 9 | egm-style | [M1](Stage-Reports/implementation_readiness_report.md) | Major | Major | Text duplicated by the generator in an acceptance criterion | Fixed | patch6 |
| 200 | Stage 9 | egm-style | [M2](Stage-Reports/implementation_readiness_report.md) | Major | Major | US-001 acceptance criteria do not cover half of the story | Fixed | patch6 |
| 201 | Stage 9 | egm-style | [M3](Stage-Reports/implementation_readiness_report.md) | Major | Major | Story acceptance criteria diverge from the "Specification criteria to prove" under them (repeated pattern) | Fixed | patch6 |
| 202 | Stage 9 | egm-style | [M4](Stage-Reports/implementation_readiness_report.md) | Major | Major | One concept has several names (repeated pattern) | Partly fixed | "Decision order", "shared cache", "Depends on" and full requirement IDs fixed. "Represented party" is kept, because the SRS uses it |
| 203 | Stage 9 | egm-style | [M5](Stage-Reports/implementation_readiness_report.md) | Major | Major | Phase Definition of Done copied into the wrong phases | Fixed | patch6 |
| 204 | Stage 9 | egm-style | [M6](Stage-Reports/implementation_readiness_report.md) | Major | Major | Vague or unmeasurable completion criteria, expected outputs and exit criteria (repeated pattern) | Fixed | All quoted criteria and outputs rewritten |
| 205 | Stage 9 | egm-style | [M7](Stage-Reports/implementation_readiness_report.md) | Major | Major | Workstream ownership contradicts itself | Fixed | patch6 |
| 206 | Stage 9 | egm-style | [N1](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Section text is a fragment or a rationale, not a description (repeated pattern) | Partly fixed | The quoted examples that affect a test or an actor were fixed; the rest are kept |
| 207 | Stage 9 | egm-style | [N2](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | "Testing Requirements" that are statements, not tests | Partly fixed | The quoted examples that affect a test or an actor were fixed; the rest are kept |
| 208 | Stage 9 | egm-style | [N3](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Unclear pronouns and actors in steps | Partly fixed | The quoted examples that affect a test or an actor were fixed; the rest are kept |
| 209 | Stage 9 | egm-style | [N4](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Copied DoD line is vague | Fixed | patch6 |
| 210 | Stage 9 | egm-style | [N5](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Acceptance criteria with a non-event trigger or an unspecified output | Partly fixed | The quoted examples that affect a test or an actor were fixed; the rest are kept |
| 211 | Stage 9 | egm-style | [N6](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Wrong verb for what the SDK does | Fixed | patch6 |
| 212 | Stage 9 | egm-style | [N7](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Undefined acronyms and vague wording for a fresh reader | Partly fixed | BFF, DGE and TAMM are defined in the glossary of the Specifications Index; vague phrases that change a test were fixed |
| 213 | Stage 9 | egm-style | [N8](Stage-Reports/implementation_readiness_report.md) | Nit | Minor | Backlog-Index points total can be confused with the task count | Fixed | patch6 |
