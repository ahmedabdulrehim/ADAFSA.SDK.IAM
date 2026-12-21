# Stage 5: Initial zoom-out review

Two fresh reviewers in parallel.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-zoom-out

### Zoom-out review: IAM & Auth SDK baseline

**Verdict: not ready for approval. 1 Blocker, 12 Majors, 7 Nits.**

I read the persona, the standard, all 15 specifications, the dependency map, all of 03-Implementation-Plan, both backlog files, the context files and the full SRS text. I also read 10 stories and the steps of selected tasks as evidence. [LIB] marks claims that rest on my own library or product knowledge and need checking.

#### Short answers

- **Split into 15:** right in general. No merge or further split is needed. The problems are ownership gaps at the seams (B1, M1, M2, M3, M4) and a dependency map that disagrees with the specs and stories (M5).
- **Over-built:** mostly no. The main case is custom token acquisition (M8). The rest is detail that comes too early (N5).
- **Hidden coupling:** yes. See Messaging and Auth packages (M4), revocation and the outbound token cache (M6), and key loading and readiness (M7).
- **Phases 3, 4 and 6 in parallel:** yes. I checked every story link and none runs between these phases. In practice, P6 cannot start before OQ-14 and OQ-16 are answered. US-033 waits for OQ-35. All of P3 and P6 sits behind US-016, which is blocked by OQ-03.
- **Phase order:** mostly driven by real dependencies, but the release gate is not (M10).
- **Epics:** sensible by topic but cyclic. Four story moves fix that (N1).
- **SRS meaning changed:** yes, in two story priorities (M11) and in the multi-issuer health rule (M7). The DP-08 and DP-13 departures are openly declared, which is correct.

#### Blocker

**B1. The inbound model does not fit BFFs, which the SRS names as SDK consumers.**
- **Where:** SPEC-AUTH-006 §12: "An endpoint that uses it stops the service at start-up, except health endpoints". Also US-017 criterion 3, TASK-042 ("Give no option to switch it off") and SPEC-AUTH-012 §9.
- **Why:**
  - SRS 1.2 says the SDK runs in every backend component, "BFFs" first. SS-IAM-FR-080 says the browser holds only a session cookie and tokens stay on the server.
  - Browser-facing BFF endpoints therefore carry no bearer token, and sign-in and callback endpoints have no user yet. As written, such a BFF gets 401 everywhere or does not start.
  - Outbound has the same gap. OnBehalfOf and Forward use the token of the inbound request, but a BFF's user token is in its session.
  - OQ-08 covers only health probes. No open question or conflict entry mentions this.
- **Correction:**
  - Add a blocking open question: does a BFF embed the full SDK, or only outbound identity plus the principal?
  - Until it is answered, state in SPEC-006 and SPEC-012 that browser-facing BFF endpoints are not covered.
  - If BFFs are in scope, define a cookie-session authentication entry and a user-token source for outbound calls. Do this before DP-03 and the fallback policy are approved.

#### Major

**M1. The "channel client" result has no place in the principal contract.**
- **Where:** SPEC-AUTH-004 §10 and §11, SPEC-AUTH-006 §11 and §13, TASK-035.
- **Why:** The classifier returns four results, but `PrincipalType` has three values and no field carries "channel client". SPEC-006 must decide on a fact that SPEC-004 does not expose. The audit actor type of such a caller is undefined too.
- **Correction:** SPEC-004 should own an explicit field or internal feature for this fact, and state which `PrincipalType` and actor type a channel client has. Extend OQ-05 to ask it.

**M2. Nobody owns refusing the acting-for header on endpoints without a permission, and the M3 pilot ignores the header.**
- **Where:** DP-12, SPEC-AUTH-007 step 9, SPEC-AUTH-006 (no link to 008), TASK-050, TASK-058, Milestones M3.
- **Why:**
  - DP-12 requires 403 when the endpoint has no permission. The check, however, sits in `DelegationRequirement`, which belongs to permission policies. The fallback and PublicRead policies never run it.
  - Between P3 and P5 only permissions that require delegation refuse. A normal permission with the header present continues as the user alone. SPEC-008 §12 forbids exactly that, and M3 is a pilot preview.
- **Correction:** Make "header present" a check for all endpoints, owned by SPEC-008 and independent of endpoint marker. Add to US-017: until US-023 is done, any request with the configured header gets 403 `AUTH_DELEGATION_DENIED`.

**M3. `Auth.TestIssuer` has no defined function, so the SEC-003 guard can be bypassed.**
- **Where:** SPEC-AUTH-002 §11 ("015; guard here"), SPEC-AUTH-015 §9 ("test issuer in `Auth.Issuers[]`") and §21.
- **Why:** SPEC-015 never uses `Auth.TestIssuer`; it puts the test issuer in the normal list. The guard then depends on the entry honestly declaring a DEV or TEST class. A kit issuer labelled production passes, but SEC-003 says "impossible to activate".
- **Correction:** Choose one path. Either the kit issuer can be activated only through `Auth.TestIssuer`, or kit issuers use a reserved issuer value that the guard refuses in protected environments whatever class is declared. Add the mislabelled case as a negative test.

**M4. Possible package cycle between Auth core and the Messaging SDK.**
- **Where:** Architecture-Analysis §4: "need no reference to this SDK, so there is no package cycle". SPEC-AUTH-009 §5: "`IActorContextProvider` for the Audit Trail and Messaging SDKs". DP-02 puts the Messaging and Caching adapters in the core package.
- **Why:**
  - DP-16 and CF-14 solve the cycle for the credential only. SRS 11.3 also has the Messaging SDK consume `IActorContextProvider`, which lives in Auth core.
  - If Messaging references that type while Auth core references Messaging, the packages form a cycle. [LIB] NuGet rejects this.
  - Every worker would also pull in the Messaging and Caching packages.
- **Correction:** Decide the direction now, as part of OQ-02. The simplest option is that Messaging exposes its own envelope hook, Auth fills it, and Messaging never references Auth. Correct the "no package cycle" statement.

**M5. The specification map is wrong in four places, and "There are no cycles" is false.**
- **Where:** Specifications-Dependency-Map.md and section 17 of the specifications.
- **Why:**

| Map says | Text or stories say |
|---|---|
| 008 does not need 012 (same level) | The default resolver sends the workload token (SPEC-008 §8); US-023 needs US-032 |
| 011 and 004 do not need each other | The revocation key is the issuer-qualified SubjectId, which 004 builds; US-028 needs US-012 |
| 007 needs 008 | US-023 (008) needs US-020 (007) |
| 014 needs 005 | The 005 writer calls the 014 facade; US-016 needs US-035, so this is a cycle |

  DP-03 has the same fault: step 2 (revocation) needs the SubjectId that step 3 (mapping) produces.
- **Correction:**
  - Add 012 → 008 and 004 → 011.
  - Let 007 own the requirement slot and 008 fill it, so the arrow is 007 → 008.
  - Move the telemetry facade contract to the foundation (001 or 002) and keep 014 for the complete signal set.
  - Put SubjectId extraction before the revocation check in DP-03 and SPEC-007 §9. Recompute the levels.

**M6. Revocation breaks a service's own cached workload token.**
- **Where:** SPEC-AUTH-011 §13 ("Any token of the subject is refused") against SPEC-AUTH-012 §15 ("Downstream answers 401 or 403: Returned to the service unchanged") and NFR-002.
- **Why:** When a workload's application role changes, every downstream service refuses its current token. The caller keeps sending that token from its cache until near expiry. Granting a role to a service could therefore cut its calls for up to about an hour. SRS FR-008 describes recovery only for the BFF.
- **Correction:** SPEC-012 should define recovery: on a downstream 401 for a workload token, discard that token and acquire once more, rate limited. Record how this fits NFR-002. Alternatively, ask whether application subjects are in scope of FR-008. Add a two-service test.

**M7. The health rule can keep new instances out of service and turns one issuer outage into a full outage.**
- **Where:** SPEC-AUTH-014 §11 and §16 ("must not start a metadata download itself"), OQ-23 interim rule ("any configured issuer... Readiness only"), TASK-027, TASK-028, TASK-095, against SPEC-AUTH-003 §16.
- **Why:**
  - No specification or task loads keys at start-up. [LIB] The Microsoft configuration manager loads on first use. "Not loaded" means unhealthy, so the instance is not ready, gets no traffic and never loads keys.
  - SPEC-003 says that with one issuer down, only that issuer's tokens get 503. With the interim rule, readiness fails on all instances, so staff are locked out when only the customer issuer is down. FR-062 says only "when no valid keys are available".
- **Correction:** Add background key loading with retry at start-up to SPEC-003 and US-011. Change the OQ-23 interim rule: some issuers without keys is degraded, none with keys is unhealthy.

**M8. Custom token acquisition is planned without evaluating the library DR-01 names.**
- **Where:** SPEC-AUTH-012 §8 and §24, TASK-078, TASK-081, TASK-084.
- **Why:**
  - DR-01 chose Microsoft.Identity.Web because it covers workload identity and on-behalf-of "without custom code". The plan writes its own `TokenAcquirer` with renewal, single-flight and cache limits.
  - [LIB] Microsoft.Identity.Web and MSAL already offer much of this, including federated assertions from AKS.
  - FR-030 does allow MSAL directly, so this is a reuse problem and not an SRS breach.
  - TASK-078 adds Azure Identity as a second token stack. AC-003-10 allows only the libraries named in SEC-001, and Azure Identity is not among them.
- **Correction:** Add this option to SPEC-012 §24 and test it in the TASK-083 proof. Write custom code only for gaps found there. Amend AC-003-10 to allow Azure Identity for the credential type.

**M9. Comparing `iat` strictly with the event time may refuse new tokens.**
- **Where:** SPEC-AUTH-011 §12 ("Compare without clock skew") and §16 ("refused once"), TASK-072, OQ-15.
- **Why:**
  - [LIB] Entra access tokens often carry an `iat` about five minutes before the real issue time. A token obtained just after a role change would then look older than the event. The user would loop through 401 and renewal for minutes, and AC-011-02 would fail.
  - [LIB] The Entra default lifetime can also exceed 60 minutes unless a policy sets it, so keeping entries for 65 minutes may be too short.
- **Correction:** In phase 0, measure `iat`, `nbf`, `exp` and the real issue time in both tenants. Add the result to OQ-14 and OQ-15 before DP-09 is approved. If it is confirmed, the comparison rule needs an architect's decision, because any tolerance also lets some old tokens pass.

**M10. The first release waits for every external contract, including a feature that is off by default.**
- **Where:** US-027 → US-040 → US-041 → US-044, Milestones M3 and M8, Definition-of-Done (Story).
- **Why:**
  - US-027 cannot be accepted without OQ-09 (TAMM transport). It is on the longest chain, so a TAMM agreement holds back version 0.1.
  - The same applies to the Delegation Service contract, the message envelope and OQ-37, which the SDK team cannot solve.
  - US-027 also depends on US-025 (delegation), although the trust gate needs only the principal, the error writer and the caller type.
  - Meanwhile the M3 pilot uses locally built packages, outside the scan and evidence chain of the template.
- **Correction:**
  - Publish a non-production 0.1 from the pipeline after P3 plus workload outbound calls. Add on-behalf-of, revocation, delegation and TAMM as later releases.
  - Remove US-027 from the needs of US-040, and US-025 from the needs of US-027.
  - Split US-028 into SDK behaviour and end-to-end acceptance (OQ-37).

**M11. Two Must requirements became Should, and three stories are not linked to the release.**
- **Where:** Backlog-Index and story files US-022 and US-037; Dependency-Graph.
- **Why:**
  - US-022 is the only story for FR-022, which is Must in the SRS. US-037 covers OBS-001 and OBS-002, which are Must in the SRS and in your own traceability matrix.
  - US-006 (environment guard), US-018 (PublicRead) and US-022 have no outgoing link, so US-044 can start without them. Phase 8 also omits phase 3 from its needs.
- **Correction:** Set US-022 and US-037 to Must. Add US-006, US-018 and US-022 to the needs of US-044, and phase 3 to the needs of phase 8.

**M12. "Four workstreams can run at the same time after phase 1" is not true.**
- **Where:** Technical-Workstreams.md, first line.
- **Why:** Workstream C starts with US-023 or US-028, which need US-020 and US-032, or US-012 and US-016. In workstream B only US-030 and US-031 can start before US-015 is done. After phase 1 the real parallel work is A, D and two stories of B.
- **Correction:** Say "after phase 2". List US-030, US-031 and US-039 as the early parallel work. Let C do P6 first, because P5 waits for P3 and P4.

#### Nits

- **N1. Epic cycles (Epic-Dependency-Map).** Move US-030, US-035 and US-039 to EPIC-001, and US-034 to EPIC-009. I checked the links: the Epic graph then has no cycles.
- **N2. US-016 comes too late.** SPEC-005 needs only 002, yet US-016 waits for US-008 and US-011, whose own criteria already need 401 and 503 responses. Build the writer right after US-007 and US-035.
- **N3. Performance proof comes last (US-042, P8).** NFR-001 covers validation and mapping only, which exist at the end of P2. Take a first measurement there.
- **N4. SPEC-003 §9 diagram.** It sends every failed second validation to 401. §16 says 503 when metadata is unreachable (OQ-30). Add that branch.
- **N5. Detail too early.** Tasks name `.cs` files for stories still blocked by open contracts (US-023, US-026, US-028). Keep them at component level until the contracts exist. Interim rules are also copied into every specification and will drift; link to the register instead.
- **N6. `Auth.Delegation.CacheSeconds` = 0 stops the service** (SPEC-002 §14). FR-041 makes caching optional, so 0 should mean "off".
- **N7. DP-09 needs the Caching SDK to list a whole set.** This is already in OQ-16. Name a fallback, such as one entry per time bucket.

#### Not checked

- Markdown files not named as target or context: the other matrices, registers and template analysis files, and the Azure DevOps import guide. I saw only search hits from some of them.
- The remaining 34 stories, all Epic files and most full task files.
- SRS figures. I had only the text extraction, so statements about Figures 5 to 8 are unverified.
- The pipeline template and validator code, the Common SRS, the ADRs and the contracts of the other UDP SDKs.
- Any [LIB] claim against current Microsoft documentation or a real tenant.
- Existing SDK repositories for reusable code. None were supplied, so the reuse check was limited to the documents.
- Story point estimates and the full 63-requirement traceability.

## Reviewer: egm-inventive-catalyst (Mode: REVIEW)

### Inventive Catalyst review (Mode: REVIEW)

I read the persona file, the whole SRS extraction, SPEC-AUTH-007/008/011/012/013, the Assumptions Register, the Architecture Analysis and the Open Questions Register. This is a document review; nothing was executed.

**Verdict: no Blockers, 6 Major, 2 Nit (all advisory).** Most of the design has no false compromise (see "Checked and balanced"). In the findings below, a design without the trade-off, or with a much smaller one, exists within the SRS. "[Library knowledge]" marks claims from my own knowledge that I did not check.

---

#### Major

##### M1. The acting-for context is dropped on downstream calls
- **Scope:** SPEC-AUTH-008 section 5 (out of scope) and section 23; SPEC-AUTH-012 section 23; OQ-13 interim rule "Do not propagate it."
- **False compromise:** trust safety against a working delegated call chain.
  - SPEC-008 section 12 says "The request never continues as the user alone." With the interim rule, the next UDP service sees exactly that: the user alone. It either refuses a valid delegated call or handles it in the user's own capacity.
  - SRS 3.4 says the represented party "travels as an acting-for context and is verified per request". Propagation therefore creates no new trust, because the receiving SDK checks the grant itself for its own permission.
- **Resolution (separate carrying from trusting):**
  - The outbound handler writes the header from the **verified** `OnBehalfOf` in the principal, never by copying the inbound header. This respects FR-026.
  - Send it only to non-External clients in OnBehalfOf or Forward mode. Never send it in Workload mode, because DP-12 refuses the header from a non-User caller.
  - Make it an explicit code option on `AddUdpOutbound`, because SRS 14.2 has no setting for it.
  - Until OQ-13 is decided, log a warning when a delegated request makes a user-context call without the context. The loss is then visible.
- **Secondary liabilities:**
  - One more resolver check per hop, reduced by the grant cache.
  - A downstream endpoint with delegation off, or without a permission, answers 403 (DP-12). This is why it must be opt-in per client.
  - Header format still depends on OQ-10.

##### M2. Background on-behalf-of calls are refused in order to limit token exposure
- **Scope:** DP-18; OQ-21; SPEC-AUTH-012 section 16, "Background work after the request: … Acquisition fails".
- **False compromise:** short life of the raw user token against user-context calls from background work.
  - FR-011 carries the principal into background work, and FR-032 makes on-behalf-of the default in user context. As designed, the default mode always fails there.
  - The raw inbound token is only needed at the moment of exchange, not later.
- **Resolution (Preliminary Action):** keep the two good parts of DP-18: drop the raw token at request end, and never fall back to the workload token. Add an explicit step that runs while the request is still alive:
  - **Option A, simplest:** the service asks for the downstream token before it starts the background work. The work item holds an opaque in-process handle to that audience-restricted token, usable until it expires. After expiry the typed exception applies.
  - **Option B, for longer work:** MSAL.NET has a long-running on-behalf-of API (`ILongRunningWebApi`) that uses a session key instead of the raw token. [Library knowledge; confirm version and External ID support.]
  - Both keep tokens in process only (FR-046). Neither covers message consumers, because messages never carry tokens (FR-045).
- **Secondary liabilities:**
  - Downstream tokens live longer in memory. Option B also keeps a refresh token in process.
  - Handles need a size limit, are lost on restart, and should be dropped when a revocation event for the subject arrives.
  - On-behalf-of itself stays blocked by OQ-35.

##### M3. The revocation lag signal misses the cases it must detect
- **Scope:** SPEC-AUTH-011 section 8 (Lag monitor), section 11 (time budget) and section 16; DP-09.
- **False compromise:** cheap background refresh against an exact 5-minute signal. The text accepts that delivery taking the full 300 seconds "would miss the limit by up to 30 seconds". Two further gaps:
  - Lag is recorded by the consumer when it handles an event. If Messaging is down, no event arrives and nothing is recorded. Section 16 nevertheless says "the lag grows and health becomes degraded".
  - The lag value is in the shared cache, so it is unreadable when the cache is the failing part.
- **Resolution (Self-Service: each instance measures itself):**
  - Define lag as **event timestamp to the time the entry is active in this instance's memory**. The 30-second refresh is then inside the measure. The default of 300 matches the 5-minute limit with no new setting.
  - Each instance also tracks locally the time since its last successful refresh, and adds that to its health decision.
  - The consumer writes a "last successful receive, including an empty receive" time. An old value shows a stopped consumer even when no events flow. Add to OQ-16: can the Messaging SDK expose this?
  - The instance that receives an event applies it to its own memory at once. It completes the message only after the shared write succeeds. SPEC-011 does not say what happens when that write fails; without this rule a cache outage can lose a revocation permanently.
- **Secondary liabilities:**
  - A small regular cache write.
  - Events are redelivered during a cache outage; this is harmless because handling is already safe for repeats. Delivery count and dead-letter limits must allow for the outage length.
  - Lag depends on the publisher's clock and on OQ-14 (time of change or of publication).

##### M4. Revocation distribution is treated as either/or, and the chosen option is equally unconfirmed
- **Scope:** DP-09; SPEC-AUTH-011 section 24, "Deliver each event to every instance | Needs a Messaging SDK feature that is not confirmed".
- **False compromise:** simple infrastructure against fast, complete distribution.
  - Broadcast is rejected as unconfirmed. The chosen design needs a whole-set read from the Caching SDK, which section 24 and OQ-16 also list as unconfirmed.
  - The design also needs a second, unstated capability. "An older event never replaces a later time" with one mutable value per subject requires an atomic compare-and-set when two consumer instances handle events for the same subject.
- **Resolution (Segmentation and Intermediary):**
  - Put an internal revocation-source interface in front of the in-memory set. Both push (an event per instance) and pull (cache snapshot) feed the same merge rule: keep the highest time per subject. The order and number of deliveries then no longer matter.
  - Make shared entries **append-only**, for example key = SubjectId plus event time. Readers take the maximum. No atomic update is needed, and the in-process set still holds the latest time per subject, as FR-008 requires.
  - Ask both capability questions in OQ-16 and choose after the answers. If both exist, use push for speed and pull for start-up and repair.
- **Secondary liabilities:**
  - More entries per subject until they expire.
  - Two feeds mean more test cases.
  - A per-instance subscription adds broker objects and their clean-up.
  - If neither capability exists, this does not remove the problem; OQ-16 stays a blocker.

##### M5. Cache loss moves the full load to the resolver
- **Scope:** SPEC-AUTH-008 section 16, "The shared cache is down: ask the resolver directly"; SPEC-AUTH-013 section 15; DP-11.
- **False compromise:** strict caching rules (FR-046) against protecting the resolver.
  - During a cache outage, or when a busy grant expires, every parallel request makes its own identical resolver call. This can open the circuit and turn a cache failure into 503 for all delegated traffic.
  - SPEC-013 section 24 correctly rules out an in-process grant cache, but sharing a call that is still running is not a cache. SPEC-012 section 16 already does this for tokens.
- **Resolution (request coalescing):** within one instance, identical checks that are in flight (same subject, type, ID and permission) share one resolver call. Nothing is kept after it completes, so FR-041 and FR-046 hold. Rules to specify:
  - A request that arrives after a `DelegationRevoked` event must not join a call started before it.
  - One caller's cancellation must not cancel the shared call.
  - Limit concurrent resolver calls.
  - Add an integration test: cache down, many parallel requests for one key, one resolver call per instance.
- **Secondary liabilities:**
  - More concurrency logic.
  - One slow call delays all who share it.
  - No help when all keys differ; the concurrency limit covers that case.

##### M6. Privileged access with low assurance: 403 or 401 is not the only choice
- **Scope:** DP-08; SPEC-AUTH-007 section 9 (steps 7 and 8) and section 16; OQ-04.
- **False compromise:** FR-025 against FR-028. The proposal accepts that the overlap "departs from the text of FR-028" and that "an administrator gets no signal to step up". The listed alternative needs a change to an FR-025 criterion, and the SRS cannot be changed.
- **Resolution (remove the overlap instead of ranking it):**
  - FR-028 says its minimum levels come from `Auth.Assurance.MinimumByPermission`. The level inside a privileged requirement is a separate value. Allow a permission to have **either** a privileged requirement **or** a minimum assurance, and stop the service at start-up when it has both. Privileged stays 403 and ordinary permissions stay 401, so the precedence rule is no longer needed.
  - Give the administrator the signal earlier: the administration channel requests the required level at sign-in. This fits SS-IAM-FR-030 (phishing-resistant MFA for privileged roles). State it in the developer guide.
  - Log a separate reason category for "role met, assurance too low". Keep the 403 body generic (FR-051).
  - Offer this as a third option in OQ-04; the decision owner must confirm the reading of FR-028.
- **Secondary liabilities:**
  - The level of a privileged permission can be changed only in code, not by setting.
  - A setting added for such a permission stops the service.
  - If the owner reads "minimum assurance level of the requested permission" as including the privileged level, the conflict remains.

---

#### Nit

##### N1. A new instance with no revocation data starts serving at once
- **Scope:** SPEC-AUTH-011 section 16, "If the cache is unreachable, it starts degraded."
- **False compromise:** availability against revocation. During a rolling update, instances with a good in-memory set are replaced by instances with an empty one. Revoked tokens can then work again until they expire.
- **Resolution (Beforehand Cushioning):** stay not ready and retry for a limited time, then start degraded as written. In a rolling update the old instances normally keep serving meanwhile. [Library knowledge: default Kubernetes behaviour, depends on deployment settings.]
- **Secondary liabilities:** slower scale-out and deployment during a cache outage; the time limit needs an approved value.

##### N2. "One token call per client" is wrong for on-behalf-of
- **Scope:** SPEC-AUTH-012 section 16, "one token call per client, not one per request".
- **Rationale:** the sentence trades fewer calls against identity separation. Read literally, two users of one client could share a call and a token.
- **Correction:** "one token call per client for workload tokens, and one per user and audience for on-behalf-of". Add a test with two users in parallel.
- **Secondary liability:** more token calls when many users arrive together; this cannot be avoided.

---

#### Checked and balanced: no false compromise detected
- **DP-05** one scheme per issuer. Merging keys would weaken isolation.
- **DP-06** configuration errors stop start-up; unreachable metadata does not.
- **DP-07** and **DP-21** refuse when the environment or token type is unknown.
- **DP-10** the higher level wins.
- **DP-11** revoked-grant marker. It removes both the key search and the race.
- **DP-13** no user token to External clients.
- **DP-16** credential before configuration. It removes the circular dependency.
- **DP-03** remote check after local checks. A user may step up and then be refused for delegation; that is a real trade-off and the cheaper side is chosen.
- **SPEC-011** comparison without clock skew. Refusing a same-second token once is a real limit of whole-second `iat`, and the safe side is chosen.
- **SPEC-013** 503 when the resolver is down. FR-052 and VE-008 require it.
- The other proposals (DP-01, 02, 04, 12, 14, 15, 17, 19, 20) contain no trade-off that I could remove within the SRS.

**Suggested order:** M3 and M4 together, because both change DP-09 and OQ-16. Then M1 and M2, which change outbound behaviour. Then M5 and M6.
