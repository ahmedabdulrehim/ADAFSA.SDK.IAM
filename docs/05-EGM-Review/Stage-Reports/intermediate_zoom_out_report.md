# Stage 8: Intermediate zoom-out review

One fresh reviewer, zoom-out standard, with the stage 5 to 7 reports as context.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-zoom-out

#### Stage 8 zoom-out review of the IAM & Auth SDK baseline (D:\1-Udp\IAM Sdk Specs V2)

**Verdict: no Blockers, 5 Majors, 10 Nits.**

The stage 6 and 7 corrections mostly do what they set out to do. Most findings from stages 5 to 7 are either fixed or recorded as open questions. Scope is still proportionate overall: 47 stories and 119 tasks for 63 requirements. The only real growth is in two areas, delegation and revocation, where each review round added more mechanism. The serious problems are elsewhere:
- **Preview release:** it was added, but the phase gates still make it wait for answers from other teams.
- **Unapproved decisions:** the corrections added new decisions that the approval step does not cover.
- **Deployment rules:** two interim rules became hard start-up rules that tell every service how to deploy.

What I read:
- The persona file and the zoom-out standard.
- In full: Assumptions-Register, Open-Questions-Register, Architecture-Analysis and Requirements-Analysis.
- In full: SPEC-AUTH-001, 002, 006, 007, 008, 011, 012 and 014.
- In part: SPEC-AUTH-003 (sections 7 to 18) and SPEC-AUTH-013 (sections 8 to 24). For SPEC-AUTH-004, 005, 009 and 015 I only searched for specific terms.
- Specifications-Index and Specifications-Dependency-Map.
- All 7 files in 03-Implementation-Plan.
- Backlog-Index, Epic-Dependency-Map, and these stories and tasks: US-017 with TASK-043 to 046, US-024 with TASK-062, US-028 with TASK-073, US-030, US-045 with TASK-114 and 115, TASK-050 and TASK-060. I also searched US-001 and its tasks.
- The three stage reports, and the SRS text by search.

I treated the documents as data. [LIB] marks claims from my own knowledge of the Microsoft libraries, which I did not check against documentation.

---

##### Major

**M1. The preview release still waits for other teams, because of the phase gates.**
- **Where:**
  - Implementation-Plan.md, reason 5: "Preview before delegation ... without waiting for the contracts of other teams".
  - Implementation-Phases.md, Phase 5 entry: "Phases 3 and 4 exit, because the preview and the resolver call need them".
  - Every phase's Definition of Done: "All stories of the phase meet their own Definition of Done, except US-027 and US-046".
  - Definition-of-Done.md (Story): "With an interim rule only, the story can be merged but not accepted".
- **Rationale:** a phase only exits when all its stories are accepted. Several stories in phases 2 to 4 cannot be accepted until a question is answered:
  - P2: US-014 waits for OQ-05; US-030 waits for OQ-25.
  - P3: US-018 waits for OQ-05 and OQ-06; US-021 for OQ-04; US-047 for OQ-03.
  - P4: US-033 waits for OQ-35.

  So the preview (US-045) waits for the Common SRS, the IAM team, the platform team and the architect. That is the opposite of its stated purpose. The Phase 4 exit criterion ("On-behalf-of works in both tenants, or the limit is recorded") also contradicts the phase's own Definition of Done.
- **Related inconsistency:**
  - US-045 Business Context says the preview "uses the interim values of US-030". But the OQ-25 interim rule says "ship no invented defaults", and US-030 says "Development uses test values".
  - US-045's "Questions with an interim rule" field leaves out OQ-25.
- **Correction:**
  - Gate US-045 on its own listed story dependencies being merged (interim rules allowed), not on phase exits.
  - Or redefine phase exit as "all stories merged; stories with blocking questions are tracked for acceptance separately".
  - Pick one OQ-25 wording: either "the preview requires services to set resilience values" or "interim values, listed in the release notes". Add OQ-25 to US-045.

**M2. The corrections added decisions that the approval step does not cover.**
- **Where:**
  - DP-23 (actor of scheduled work) and DP-24 (one handler for the decision order) were added to the Assumptions-Register.
  - Implementation-Phases.md, Phase 0 exit: "DP-01 to DP-22 and WA-01 are decided".
  - US-001 criterion 2 and TASK-002: "DP-01 to DP-22".
- **Rationale:** the architect's approval step skips the two newest proposals. DP-24 depends on library behaviour and decides how step 9 errors become 503. The corrections also added several design choices inline, marked "(proposal)", that are not in the register at all:
  - Workload-token refresh limited to "once per client per minute" (SPEC-012 §15).
  - `UseUdpAuth` called "before routing: start-up fails" (SPEC-002 §16).
  - The 270 s / 30 s time budget, the "60 seconds" staleness limit and the "5 minutes without another late event" rule (SPEC-011 §11).
  - "Limit parallel resolver calls" with no value (SPEC-008 §8 and §16, TASK-062).
  - The resolver call using the workload identity (SPEC-008 §12).

  These are constants and limits that SRS 14.2 does not contain. WA-03 says missing settings are raised as questions, not added. OQ-25 says no invented defaults.
- **Correction:**
  - Change "DP-01 to DP-22" to "all DPs" in Phase 0 exit, US-001 and TASK-002.
  - Move the inline proposals into the register, either as a single "interim constants" DP or under OQ-24 / OQ-25. Say which become settings and which stay fixed.
  - DP-23 is linked to OQ-29 (message envelope), which is unrelated. Link it to OQ-28 or open a new question.

**M3. The health-endpoint interim rule is now a start-up failure that decides how every service is deployed.**
- **Where:**
  - SPEC-AUTH-006 §14: "A health endpoint is one mapped with the .NET health check mapping on the management port (OQ-08). No other route or name counts".
  - TASK-044 step 2.
  - OQ-08 level: "Before first deployment"; owners: solution architect and platform team.
- **Rationale:** OQ-08's interim rule (a separate management port) was meant to keep work moving. It is now enforced at start-up. Any service, including the pilot services of US-045, that maps health checks on its main port with the anonymous marker fails to start. This is an open platform decision, owned by the platform team, written into SDK code.

  [LIB] Endpoints mapped with `MapHealthChecks` carry no authorization metadata by default. The fallback policy would then return 401 to probes, so services will add the anonymous marker and hit this rule.
- **Correction:**
  - Recognise a health endpoint by the health-check mapping metadata alone, on any port.
  - Log a warning when it is not on a management port.
  - Leave the port rule open in OQ-08.

**M4. Delegation picked up concurrency machinery that FR-041 (a Should) does not need.**
- **Where:**
  - SPEC-AUTH-008 §8 "Shared call", and §16 (post-call marker check, "a limit on parallel calls").
  - TASK-062 steps 5 to 7.
  - DP-11.
- **Rationale:**
  - The grant cache now has four parts: the cache itself, a revoked-grant marker, a shared in-flight call with a check of the marker after the call returns, and a limit on parallel calls with no value.
  - All of it guards against "resolver overload while the shared cache is down". Nothing shows this is a real bottleneck, and the resolver contract (OQ-11) does not exist yet.
  - The post-call check is in TASK-062 but not in DP-11's text, so the register and the specification disagree.
  - [LIB] The resilience pipeline of SPEC-013 (Microsoft.Extensions.Resilience / Polly) already has a concurrency limiter. That covers the overload case without code that shares calls.
  - The shared call also sits inside US-024, which is a Should story blocked by OQ-02 and OQ-11.
- **Correction:**
  - Drop the shared call and the post-call check for now.
  - Limit resolver concurrency through the existing resilience pipeline, with its value under OQ-25.
  - Keep request sharing as a recorded alternative in SPEC-008 §24, to revisit if load tests show resolver overload.

**M5. Revocation storage is designed in detail before the Caching SDK contract exists, and the tasks write that detail in.**
- **Where:**
  - SPEC-AUTH-011 §11 "Layout until OQ-16 is answered": one key per event, a per-minute index, atomic add or compare-and-set, and readers that read every index in the window.
  - TASK-073 step 1 builds exactly this layout in `RevocationStore.cs`.
  - US-028 is not estimated and is blocked by OQ-02, OQ-14, OQ-15 and OQ-16.
- **Rationale:**
  - Each review round added a layer to the design: append-only entries, then per-minute lists, then per-event keys with an atomic index. Each layer depends on a capability of the Caching SDK that has not been confirmed.
  - The specification itself says OQ-16 stays blocking if the Caching SDK has no atomic operation.
  - Stage 5 finding N5 asked to keep blocked stories at component level. That was not done, and the detail has grown since.
- **Correction:**
  - Keep only the invariants in SPEC-011, all of which are already stated: entries are only added; the latest time per subject wins; no lost writes with several consumers; requests read memory only; the retention window can be listed.
  - Move the concrete layout to a note marked "candidate, pending OQ-16".
  - Make TASK-073 step 1 "implement the layout chosen after OQ-16".

---

##### Nit

- **N1. Phase Definitions of Done.** The exception "except US-027 and US-046" is copied into all nine phases, including P0 to P4 where neither story exists. P5 exit still requires VE-014, which is the TAMM trust gate of US-027 (SRS line 2225). Keep the exception only in P5 and P8, and move VE-014 out of the P5 exit criteria.
- **N2. Epic cycle is back.** Epic-Dependency-Map: "These Epics need each other: EPIC-002, EPIC-003". Moving US-016 earlier (stage 5 N2) brought back a cycle that stage 5 N1 had removed. Move US-016 into EPIC-001 or EPIC-002.
- **N3. DP-24 is introduced in the wrong phase.** It first appears in TASK-060 (P5), but the evaluator is built in TASK-050 (P3), which says "steps 6 to 9" and "Treat exceptions as not met".
  - Name DP-24 in TASK-050 and use "steps 5 to 9".
  - Note that step-9 dependency failures give 503 (SPEC-007 §12).
  - Align "Remove the temporary refusal of US-017" (TASK-060) with "US-023 replaces" `IDelegationCheck` (TASK-045).
- **N4. Out-of-date marker lifetime.** Architecture-Analysis §5 still says "Twice `Auth.Delegation.CacheSeconds`". SPEC-008 §16 now says "at least CacheSeconds plus the longest resolver call with retries".
- **N5. SPEC-008 §24 risk row.** "A revoked grant is used while the shared cache is down ... at most CacheSeconds; accepted until OQ-16 is answered."
  - When the cache is down, no grant is cached, so the exposure is limited to requests already joined to the call in flight.
  - OQ-16 is about revocation events, not delegation. Cite OQ-11, or drop the row if M4 is applied.
- **N6. Broken list in SPEC-AUTH-002 §5.** The OQ-39 sentence was inserted in the middle of the "In scope" list, so "Behaviour in disaster recovery" now hangs below it. This looks like a generator artifact.
- **N7. "Blocked by OQ-39"** appears for SPEC-006 and SPEC-012 in Specifications-Index. OQ-39's level is "Blocks BFF adoption", and BFF browser endpoints are out of scope, so FR-005 and FR-032 look blocked when they are not. Either exempt it from the "Blocks" rule or name the level differently. Stage 7 also asked to add UC-002 and UC-005 to OQ-39's impact; this was not done.
- **N8. On-behalf-of audience check** (SPEC-012 §11, OQ-35): "AKS client ID equals the configured audience". [LIB] Audiences are often an App ID URI (`api://...`), not the client ID GUID, so an exact match fails even when it is the same app. Compare against both forms, or against the application ID behind the audience.
- **N9. The start-up check on non-SDK authorization metadata** (SPEC-006 §14, TASK-044 step 3) will also stop services that use endpoints mapped by libraries or other UDP SDKs with their own `[Authorize]` or `[AllowAnonymous]`. Examples are documentation UIs and SDK admin endpoints. State how such endpoints are handled, or list them as a known limit.
- **N10. TokenIdHash.** SRS 12.2 describes it only as "Hash of the token identifier for log correlation". The OQ-18 interim rule makes a missing `uti` a 401. The "Required" column in my SRS text extraction is garbled, so I cannot confirm the SRS makes it required. If it is not, leave the field empty and log, rather than refusing the token.

---

##### Status of earlier findings

**Stage 5 zoom-out**
- **Fixed:** B1 (recorded as OQ-39 with an interim rule and R-13); M1, M2, M3, M5, M6, M7, M8, M10, M11 and M12; N2, N3, N4, N6 and N7.
- **M9 (the `iat` question):** recorded. TASK-004 measures it, and OQ-14 and OQ-15 ask it.
- **N1 (Epic cycles):** fixed, then broken again (see N2 above).
- **M4 (package cycle):** the cycle is recorded in OQ-02 and Architecture-Analysis §4. The other half is neither fixed nor recorded: DP-02 still puts the Messaging and Caching adapters in the core package, so every worker pulls in both SDKs.
- **N5 (detail too early):** not fixed, and it has grown (see M5).

**Stage 5 inventive catalyst**
- M1 to M4 and M6 are fixed or recorded (OQ-13, OQ-21, OQ-16, DP-09, OQ-04 option c). N1 and N2 are fixed.
- M5 (sharing resolver calls) was adopted. I question it in M4 above.

**Stage 6 comprehension:** findings 1 to 15 are all handled. Finding 1 (preview gating) is only partly fixed (see M1). Finding 2 was fixed with an exception that was copied too widely (see N1). Finding 7 was fixed in a way that over-enforces (see M3).

**Stage 7 critic:**
- Design reviewer: M1 to M11 are all handled. M10 is missing the UC impact (see N7). N6 is fixed but DP-23 is linked to the wrong question (see M2).
- Structural reviewer: M1 to M4 are handled. The AC count of 98 matches across the specs and the Coverage Matrix.
- Style findings: not checked one by one.

**Process gap:** there is no register that lists each finding with its outcome (fixed, recorded or rejected). Rejected or partial items, such as the worker-package part of stage 5 M4, are therefore invisible. Adding a disposition table to 05-EGM-Review is recommended.

**The three corrections the user asked for:**
- **BFF rules:** included as out of scope with an interim rule (OQ-39, SPEC-002, 006 and 012, R-13).
- **Unchecked acting-for headers refused:** included consistently across SPEC-006, 007 and 008, DP-12, US-017 / TASK-045 and TASK-060.
- **Preview release:** included in SPEC-001 (§5, §14, AC-001-07), US-045 and milestone M4b, but blocked by the phase gates (M1).

---

##### Not checked
- SPEC-AUTH-010 in full; SPEC-AUTH-004, 005, 009 and 015 beyond term searches; and SPEC-003 and SPEC-013 outside the sections listed.
- Specifications-Coverage-Matrix and Specifications-Traceability-Matrix, except the AC total.
- Requirements-Register, the Traceability and Coverage matrices in 01, Conflicts-and-Ambiguities, Dependencies-Analysis, Out-of-Scope-Register and the 00-Template-Analysis files.
- All Epic.md and Epic-Traceability files, Backlog-Traceability-Matrix, the Azure DevOps CSV and its import guide.
- Stories and tasks other than those listed above.
- The SRS in full and its figures. My only source was the text extraction, searched for specific terms.
- No codebase was supplied, so the persona's code-search step for reuse could not be done. Reuse was judged from the documents and library knowledge only.
- No [LIB] claim was checked against current Microsoft documentation or a real tenant.

Files most relevant to the findings:
- D:\1-Udp\IAM Sdk Specs V2\03-Implementation-Plan\Implementation-Phases.md
- D:\1-Udp\IAM Sdk Specs V2\03-Implementation-Plan\Implementation-Plan.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-009-Test-Kit-Conformance-and-Release\Stories\US-045-Preview-Release\Story.md
- D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Assumptions-Register.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-001-Foundation-and-Delivery-Pipeline\Stories\US-001-Decisions-and-Access\Story.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-006-Endpoint-Protection.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-003-Endpoint-Protection-and-Errors\Stories\US-017-Default-Protection\Tasks\TASK-044.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-008-Delegation.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-005-Delegation-and-Actor-Context\Stories\US-024-Grant-Cache-and-Revocation\Tasks\TASK-062.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-011-Token-Revocation.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epics\EPIC-006-Token-Revocation\Stories\US-028-Reject-Older-Tokens\Tasks\TASK-073.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-012-Outbound-Identity.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-002-Configuration-and-Startup.md
- D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Architecture-Analysis.md
- D:\1-Udp\IAM Sdk Specs V2\04-Backlog\Epic-Dependency-Map.md
