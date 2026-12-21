# Stage 6: Comprehension test

One fresh reviewer, no document standard and no extra context. The reviewer was stopped once by a usage limit and resumed from its saved state.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-comprehension

Mode: REVIEW (Comprehension Goldfish). I read the persona file and every file in scope: all 19 files in 02-Specifications, all 7 in 03-Implementation-Plan, 04-Backlog\Backlog-Index.md, and all of EPIC-003 and EPIC-006 (epic files, traceability files, stories and tasks). No document standard was supplied, so I checked only whether the documents can be understood on their own. I opened files outside the range only to check that IDs resolve: 04-Backlog\Backlog-Traceability-Matrix.md and EPIC-009 traceability (AC-011-01 is assigned to US-046), and 01-Requirements-Analysis\Open-Questions-Register.md (OQ-24 exists: "Settings refreshed without restart"). I did not need either to understand the main text. Nothing was modified.

#### What this proposes

This set designs an Auth SDK: three NuGet packages (core, AspNetCore, TestKit) on .NET 10. A UDP backend service adds it with two calls, `AddUdpAuth` and `UseUdpAuth`. The SDK then:
- checks every bearer access token in the service itself, against several configured issuers;
- turns the token into one `UdpPrincipal` that looks the same whatever identity product issued it;
- refuses tokens issued before a role-change or account-disabled event;
- protects every endpoint by default, with a narrow PublicRead exception for channel clients;
- decides access by named permissions, inside the process, in a fixed 10-step decision order;
- checks acting-for (delegation) headers against an external resolver;
- gives exactly five refusal shapes (401, 401 step-up, two kinds of 403, 503);
- handles outbound tokens (workload, on-behalf-of, forward) without secrets;
- emits logs, metrics, spans and health without leaking data;
- ships a test kit and a conformance suite.

Many items are still open questions (OQ). Each has an interim rule: work can be merged under it but not accepted. Browser-facing BFF endpoints that use a session cookie are explicitly outside this baseline (OQ-39).

#### How the existing system works, per this document

Every service is behind API Management and a service mesh, but trusts neither. Tokens come from Entra staff and customer tenants. TAMM is a separate channel that may name an end-user but whose user tokens are refused. Several things belong to other teams: Common SRS error envelope, Configuration, Messaging, Caching, Logging/APM and Audit Trail SDKs, the Empowerment & Delegation Service, and the IAM event publisher. Their contracts have not been supplied. The SDK therefore codes against .NET abstractions and fakes. ADAFSA's shared pipeline template (Build, Scan, Publish) builds and publishes the packages to an internal feed, unsigned for now. The plan has nine phases (P0 to P8), 9 epics, 47 stories and 119 tasks, and no dates. 16 stories cannot be estimated until blocking questions are answered.

#### Findings

##### Blocker
None. I could paraphrase every section, and every ID I checked resolves. The counts all match: 63 requirements, 96 acceptance criteria, 119 points over 31 stories, 119 tasks, 47 stories.

##### Major

1. **The preview release is gated in contradictory ways.**
   - Implementation-Phases.md, Phase 5 "Entry criteria": "Phases 3 and 4 exit, ...; contracts of OQ-10 and OQ-11 known". But US-045 (Preview) is a Phase 5 story, and Milestones.md says "A preview is published ... at the start of phase 5".
   - Implementation-Plan.md reason 5 says the preview comes "without waiting for the contracts of other teams".
   - The Phase 5 "Technical approach" also says to build against the fake resolver first.
   - Separately, US-045 depends on US-032, which depends on US-030, which is blocked by OQ-25 (resilience values). So the preview cannot be accepted until OQ-25 is answered either. Implementation-Plan.md ("Can start without blocking answers") does not list US-045 and does not say why.
   - Correction: make OQ-10/OQ-11 an entry criterion for US-023, US-024 and US-026 only, not for the whole phase. Give US-045 its own entry criterion, for example "P3 and P4 exit". Either state that the preview ships under the OQ-25 interim rule, or list OQ-25 as a blocker of the preview.

2. **The milestone promise contradicts the phase Definition of Done.**
   - Milestones.md says the first complete version "does not wait for" US-027 or US-046.
   - But every phase's DoD is "All stories of the phase meet their own Definition of Done". US-027 is in Phase 5 (and Phase 5 exit needs VE-014). US-046 is in Phase 8 itself. Phase 8 entry is "Phase 7 exit", which needs "Phases 3 to 6 exit".
   - So M8 does wait for both.
   - Correction: move US-027 and US-046 to a post-release phase. Or state in Implementation-Phases.md that these stories are excluded from the P5/P8 DoD and exit gates.

3. **Phase 3 has an exit criterion that cannot be met.**
   - Implementation-Phases.md, Phase 3 exit: "All rows of the decision table except delegation and asserted user pass".
   - Row 3 of SPEC-AUTH-007 §9 (revocation, owner SPEC-AUTH-011) is built in Phase 6.
   - Correction: change it to "...except revocation (step 3), asserted user (step 4) and delegation (step 9)".

4. **The parallel-work statement contradicts the phase gates.**
   - Technical-Workstreams.md: "During phase 2, workstream A leads. Only US-031 can run next to it without waiting."
   - US-031 is a P4 story, and Phase 4 entry is "Phase 2 exit". Also, the P2 stories US-030 (workstream B) and US-039 (workstream D) obviously run during phase 2.
   - Correction: list the stories that really run outside workstream A in P2 (US-030, US-039). Either drop US-031, or relax the Phase 4 entry criterion for US-031 explicitly.

5. **The refusal of unchecked acting-for headers has no position in the decision order** (US-017 AC3 / TASK-045).
   - TASK-045 says "Add a check for the configured header on every endpoint, with or without a marker. Answer 403".
   - It does not say where the check runs relative to steps 1–8 of SPEC-AUTH-007 §9. If it runs as early middleware, a caller with no token or an invalid token who sends the header gets 403 instead of 401, against the rule "The first failing step decides".
   - It also does not say whether the refusal applies when `Auth.Delegation.Enabled` is false (SPEC-AUTH-008's flowchart says yes), or how US-023 "replaces" it.
   - Correction: add to TASK-045 "Runs as step 9, only after steps 1–8 passed; applies whatever the value of `Auth.Delegation.Enabled`; exposed as the internal `IDelegationCheck` that US-023 replaces". Add the test "header plus no token gives 401".

6. **The correlation ID source is undefined until a blocked story.**
   - SPEC-AUTH-005 §16 says "The platform rule decides; see OQ-03". TASK-118 says "Take the correlation ID from the platform's source".
   - Yet US-016 (P2) already writes the correlation ID into every refusal, and SPEC-AUTH-014/OBS-002 require it to equal the log and trace values.
   - TASK-041 does not say where the value comes from. One engineer will use `HttpContext.TraceIdentifier`, another `Activity.TraceId`, another an incoming header.
   - Correction: add an interim rule to SPEC-AUTH-005 §14 and TASK-041 that names one source. Then TASK-118 changes only that source.

7. **The "health endpoint" exception has no recognition rule.**
   - SPEC-AUTH-006 §12 and TASK-044 step 2: "Stop on an anonymous marker outside health endpoints".
   - Neither says how the inspector knows an endpoint is a health endpoint. Options include route prefix, `MapHealthChecks` metadata, or the management port from the OQ-08 interim rule. Two engineers will build different exemptions, and one is a bypass risk.
   - Correction: state the rule in SPEC-AUTH-006 §14 and TASK-044, for example "endpoints registered via `MapHealthChecks` on the management port only".

8. **FR-050 and FR-052 are proven only in a blocked story, so the preview ships without proof of fail-closed behaviour.**
   - EPIC-003 Epic-Traceability.md assigns AC-005-01, AC-005-02 and AC-005-05 (identical 401 bodies; 503 and never 200) only to US-047, which is blocked by OQ-03.
   - These are behavioural guarantees that the minimal body can already prove. US-045 does not depend on US-047.
   - Correction: move AC-005-01, AC-005-02 and AC-005-05 to US-016 (or US-017) and prove them with the minimal formatter. Keep only "body follows the Common SRS schema" in US-047.

9. **TokenIdHash is required, but its source and algorithm are undefined.**
   - SPEC-AUTH-004 §11: "TokenIdHash | Yes | Not given in the SRS (OQ-18)". §14: "A missing required field makes the token unusable: 401".
   - The OQ-18 interim rule "Map both in the profile" does not say which claim (`jti`? `uti`?), which hash, or what happens for tokens without that claim. Every token could be refused, or every engineer may invent their own hash.
   - Correction: add the interim claim and algorithm to §11, for example "SHA-256 of `uti`, else `jti`; when both are missing, hash the signature". Or make the field optional until OQ-18 is answered.

10. **The default outbound mode contradicts itself across specs.**
    - SPEC-AUTH-002 §11: `Auth.Outbound.<client>.Mode` default "OnBehalfOf in user context, otherwise Workload".
    - SPEC-AUTH-012 §9: "External client, no mode set | None | No UDP token".
    - An options model built from SPEC-AUTH-002 sends a workload token to external systems.
    - Correction: in SPEC-AUTH-002 §11, change the default to "OnBehalfOf in user context, otherwise Workload; none for External clients (SPEC-AUTH-012)".

11. **The on-behalf-of tenant rule is inconsistent within SPEC-AUTH-012.**
    - §9 (DP-15) says to use "a client ID registered for this service in that tenant".
    - §11 says "There is no setting for client ID or tenant ... On-behalf-of stays blocked for any tenant whose client ID is unknown".
    - The OQ-35 interim rule says "On-behalf-of works for the same tenant only".
    - "Same" as what is never said (the AKS workload tenant?). Neither text says what happens for a customer-tenant user in user context with no mode set: typed exception or workload fallback.
    - Correction: state one rule, for example "OBO only when the inbound issuer's tenant equals the AKS Workload Identity tenant; otherwise typed exception (VE-011); never fall back to Workload".

12. **The shape of `Auth.TestIssuer` is undefined.**
    - SPEC-AUTH-002 §11 gives only "DEV and TEST only". SPEC-AUTH-015 §9 says "Tests switch the test issuer on through `Auth.TestIssuer`".
    - No document gives its fields (name? audiences? profile?) or how they relate to the reserved name of DP-22.
    - Correction: add a field table to SPEC-AUTH-002 §11, and name the reserved issuer name.

13. **The revocation "recent set" read is not implementable as written** (TASK-073 / SPEC-AUTH-011 §11).
    - The store is "Key: SubjectId and event time. Entries are only added", and each instance must "Read the recent revocation set" every 30 seconds.
    - A key-value cache cannot list keys by time without a known index. SPEC-AUTH-011 §24 admits this depends on OQ-16, yet TASK-073 gives no interim structure.
    - Correction: give an interim layout in TASK-073, for example one append-only list per minute bucket under a fixed key, read for the last 65 minutes. Or mark TASK-073 as waiting for OQ-16.

14. **The stopped-consumer and lag-recovery thresholds are undefined** (TASK-076 / SPEC-AUTH-011 §8, §16).
    - The lag monitor "reads the time of the last successful receive, to see a stopped consumer", and SPEC-AUTH-011 §16 says "the time of the last receive gets old and health becomes degraded".
    - No age is given. Revocation events are rare, so any fixed value will flag healthy quiet systems.
    - "Return to healthy after recovery" does not say how long one late event keeps health degraded.
    - TASK-076 also introduces "last refresh older than 60 seconds", a number the spec does not contain.
    - Correction: define in SPEC-AUTH-011 §11 how long degraded lasts after a late event, and either a heartbeat or a receive-age limit tied to a setting. Reference SPEC-AUTH-011 from the 60-second rule.

15. **"Revocation disabled" is defined two ways.**
    - AC-011-05: "no event is consumed".
    - US-028 AC4: "when an event arrives, then nothing changes".
    - TASK-074 step 4 skips only the check, and TASK-072 never says not to subscribe.
    - Consuming and discarding completes messages; not subscribing leaves them in the queue. These are different behaviours.
    - Correction: add to TASK-072 "Do not register the consumer when `Auth.Revocation.Enabled` is false", and align US-028 AC4 with AC-011-05.

##### Nit

- **Undefined project terms.** These are never expanded or linked inside the read range: UDP, ADAFSA, BFF (used in the SRS quote of FR-008 and in the bold OQ-39 out-of-scope lines), TAMM (SPEC-AUTH-010 says only "TAMM is a channel"), UAE PASS (AC-007-03), OMH SLO (SPEC-AUTH-014), DGE (Risk-Register R-10), "channel client" (its definition is OQ-05 but no working description is given). Add a glossary link to Specifications-Index.md.
- **Package location conflict.** TASK-041 puts the writer in `src/ADAFSA.Sdk.Auth/Errors` plus the AspNetCore package. TASK-118 puts the formatter in `src/ADAFSA.Sdk.Auth.AspNetCore/Errors`. TASK-042 scans "outside `Errors/`" without naming which package. Name one folder.
- **Interim rule ignored.** TASK-047 step 1 needs "the declaration form from OQ-06", but SPEC-AUTH-006 §10 already gives an interim rule (the marker accepts the response type). Reference the interim rule.
- **Wrong spec references.** TASK-045 cites SPEC-AUTH-002 and SPEC-AUTH-006, but the rule comes from SPEC-AUTH-008 (DP-12). Add SPEC-AUTH-008.
- **Unspecified extension point.** TASK-044 step 3 "Let other stories add rules" does not name the extension point.
- **Puzzling readiness entries.** Specifications-Coverage-Matrix.md marks FR-001 and FR-033 "Blocked: OQ-03" (error envelope) with no explanation. FR-002 is "confirm OQ-30", though OQ-30 is tagged "Before FR-052 acceptance".
- **Borderline AC wording.** US-028 AC1 "30 seconds after its delivery ... every instance answers 401" sits exactly on the refresh interval, and "delivery" to which instance is unclear. Say "within 30 seconds after the shared write".
- **Unrelated open decision.** Implementation-Phases.md Phase 7 lists OQ-24 (settings refreshed without restart), which no phase-7 specification mentions.
- **Ordering.** Risk-Register.md lists R-13 before R-12.
- **Entry criterion vs DoD.** Phase 6 entry requires "US-030 done", but US-030 cannot be accepted before OQ-25, and the DoD distinguishes merged from accepted. Say "merged".

#### Files in scope
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\ (all 19 files)
- D:\1-Udp\IAM Sdk Specs V2\03-Implementation-Plan\ (all 7 files)
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Backlog-Index.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-003-Endpoint-Protection-and-Errors\ (complete)
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-006-Token-Revocation\ (complete)
