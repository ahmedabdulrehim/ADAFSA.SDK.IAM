# Stage 7: Critic review

Three fresh reviewers in parallel, single pass (uninterrupted mode). Standards: feature-spec-standard for design and structure.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-design

**Design Critic review (Mode: REVIEW): 02-Specifications, IAM & Auth SDK**

**Verdict: no Blockers, 11 Majors, 7 Nits.** The 15-spec structure follows the feature-spec standard: every spec has scope, goals and non-goals, an architecture section, alternatives (§24) and risks. Most fixes from the earlier reviews hold (status list at the end). The remaining problems are at the seams between the SDK and ASP.NET Core, in shared-state concurrency, and in how failures are classified.

**What I read:** the persona, the standard, all 15 SPEC-AUTH files, the Index, the Coverage Matrix and the Dependency Map. Of the Traceability Matrix I read only the first 40 lines. From the context I read Assumptions-Register and Architecture-Analysis in full, Open-Questions-Register lines 48 to the end, CF-31 of Conflicts-and-Ambiguities, the three stage reports, and SRS extraction lines 2020–2069 plus search hits.

[LIB] marks claims from my own knowledge of the Microsoft libraries or Entra, not from the supplied files. Check them before acting.

---

##### Major

**M1. The decision order and the "unchecked acting-for header is refused" rule can be bypassed outside SDK markers** [LIB]
- **Where:** SPEC-AUTH-006 §8 "Fallback policy | Requires a User principal on every endpoint without a marker" and §12 (only the anonymous marker is policed). SPEC-AUTH-008 §8 "Header check | Runs for every endpoint, also without a permission marker".
- **Rationale:**
  - The ASP.NET Core fallback policy applies only to endpoints that carry no authorization metadata [LIB].
  - An endpoint with plain `[Authorize]`, `[Authorize(Roles=...)]` or `.RequireAuthorization("x")` uses the default or a named policy instead. That endpoint skips step 5 (caller type), skips step 9 (so an acting-for header is silently ignored, against FR-040), and checks raw roles (against FR-020).
  - Terminal middleware and `Map`/`Run` branches outside endpoint routing are never authorized at all.
  - So correction 2 ("unchecked acting-for headers are refused") holds only on endpoints that carry SDK markers.
- **Correction:**
  - In SPEC-006 §12/§14, make the inspector stop start-up on any authorization metadata that is not an SDK marker (except health endpoints).
  - Also set `DefaultPolicy` to the same policy as the fallback.
  - State that requests outside endpoint routing are not supported and add a negative test.
  - In SPEC-006 §8, name the slot where SPEC-008's header check plugs into the fallback and PublicRead policies. Today the dependency map has no 006↔008 link for it.

**M2. The order in SPEC-007 §9 is not what ASP.NET Core evaluates by default** [LIB]
- **Where:** SPEC-AUTH-007 §9 "The first failing step decides … The remote check comes last because it costs most". §12 "Evaluation errors count as 'not met'".
- **Rationale:**
  - By default `InvokeHandlersAfterFailure` is true and handlers run in registration order, not requirement order [LIB]. The delegation handler, which makes a remote call, therefore also runs for requests that already failed at steps 6 to 8.
  - That costs resolver load on refused requests.
  - An exception from the resolver inside a handler either becomes a 500 or, under §12, a 403. Neither is the outcome the table requires.
- **Correction:** State the mechanism in SPEC-007 §8:
  - Use one composite SDK handler per permission policy that runs steps 5 to 9 in order and stops at the first failure, or
  - set `InvokeHandlersAfterFailure = false` and fix the handler order.
  - Add a test: a request that fails step 6 with an acting-for header makes zero resolver calls.

**M3. Dependency failures inside authorization become 403 instead of 503**
- **Where:**
  - SPEC-AUTH-007 §12 "Evaluation errors count as 'not met'"
  - SPEC-AUTH-008 §8 "Default resolver | Calls … with the workload token" and §10 "Throws for technical failure"
  - SPEC-AUTH-012 §15 "Token acquisition fails … Typed exception"
- **Rationale:**
  - When the token endpoint is down, the default resolver cannot get its workload token. A typed exception is thrown inside an evaluator and, under 007 §12, the user gets 403 `AUTH_DELEGATION_DENIED`.
  - FR-052 and VE-008 require 503, distinct from 403, and SRS chapter 13 tells 403 callers not to retry with the same token.
  - The same applies to shared-cache exceptions on the grant-cache path.
- **Correction:** In SPEC-007 §12 and §15, add a precedence rule:
  - A dependency failure during step 9 (resolver, resolver token acquisition, or a timeout or open circuit) maps to 503 `AUTH_DEPENDENCY_UNAVAILABLE`.
  - A cache failure falls through to the resolver (008 §16).
  - Only non-dependency evaluator errors count as "not met".
  - Add a row to SPEC-008 §15 and a test with the token endpoint down.

**M4. The interim revocation layout puts back the mutable shared value that DP-09 removed**
- **Where:** SPEC-AUTH-011 §11: "One list per minute under a key made of a fixed prefix and the minute … This works with a plain key-value cache." DP-09 (Reason column): "writes one entry per event … never changes an entry".
- **Rationale:**
  - Appending to a list in a plain key-value cache is read-modify-write. DP-09 uses competing consumers, one per service instance, so two instances that handle events in the same minute can overwrite each other.
  - Both writes "worked", both messages are completed, and one revocation is lost for every instance except the one that wrote it. That breaks FR-008.
  - Checking after the write does not help, because a later writer can still overwrite.
- **Correction:**
  - Remove "works with a plain key-value cache".
  - Make an atomic append or set-add primitive, or an atomic compare-and-set, an explicit capability question in OQ-16.
  - Until it is confirmed, mark the layout as unsafe with more than one consumer instance, or use one key per event plus a per-minute index written with compare-and-set.
  - Add a test: two consumers, two events in the same minute, both visible.

**M5. The "must not join an older shared call" rule cannot be implemented as designed**
- **Where:** SPEC-AUTH-008 §16: "A request that arrives after a DelegationRevoked event must not join a call that started before it." §8 shared call; DP-11.
- **Rationale:**
  - Only one competing consumer instance receives the event, and it writes the marker to the shared cache.
  - Another instance with a resolver call in flight has no local knowledge of the revocation, so new requests join that call and get the pre-revocation grant.
  - The same stale result also reaches the request that started the call, because the marker is checked only on cache hits, not on fresh resolver results.
- **Correction:**
  - Replace the rule with a check after the call: when the shared call returns a grant, every waiter checks the revoked-grant marker for that GrantId before accepting it (one cache read).
  - If the cache is down, accept and record this residual window in §24.
  - Add an integration test: the revocation lands during an in-flight call on another instance.

**M6. Wiring "unhealthy" to readiness hides the 503 contract and fails every instance at once**
- **Where:** SPEC-AUTH-014 §11 health table. OQ-23 interim rule: "Unhealthy when none has. Readiness only." SPEC-AUTH-011 §16: "loads the set before it reports ready".
- **Rationale:**
  - In a metadata outage longer than `MaxCacheHours`, all instances turn unhealthy at the same moment. Kubernetes then removes them all from the service, so callers get gateway or connection errors instead of 503 `AUTH_DEPENDENCY_UNAVAILABLE` (FR-052, AC-005-05) [LIB].
  - When the outage ends, the instances recover only through probe cycles.
  - The SRS says which states exist but not which probe uses them. OQ-23 asks this, and the interim rule answers it in the riskiest way.
- **Correction:** Keep OQ-23 open. Change the interim rule:
  - Gate only new instances on "keys not loaded" and "revocation set not loaded", through a startup probe.
  - Running instances stay ready, answer 503 with the envelope, and report unhealthy as a health signal only.
  - Record the trade-off in SPEC-014 §24.

**M7. The on-behalf-of interim rule assumes the AKS Workload Identity client is the API's audience app** [LIB]
- **Where:** SPEC-AUTH-012 §11 and OQ-35: "until this is answered, only the tenant of AKS Workload Identity has a known client ID". DP-15 Reason: "The exchange must be made by the application that is the audience of the inbound token".
- **Rationale:**
  - On-behalf-of works only when the client making the exchange is the same app registration as the inbound token's `aud` [LIB].
  - The AKS workload identity is often a user-assigned managed identity, which cannot do on-behalf-of. Even when it is an app registration with a federated credential, it is the API's audience only if registrations are set up that way.
  - So AC-012-03, the default user-context path, may fail with a runtime Entra error even in the AKS tenant.
- **Correction:**
  - Narrow the interim rule: on-behalf-of runs only when the AKS client ID equals the configured audience (app ID) of the issuer that validated the token. Otherwise throw the typed exception with a distinct reason.
  - Check this at start-up and log the result.
  - Add "is the workload identity an app registration that is also the API audience?" to OQ-35. Do not decide it.

**M8. Dropping the workload token on downstream 401 has no limit**
- **Where:** SPEC-AUTH-012 §15: "the cached token is dropped once, so that the next call gets a new one".
- **Rationale:** This is a partial fix of earlier finding M6. A downstream that is misconfigured (wrong audience or missing app role) answers 401 to every call. Each 401 then forces a token call, which breaks NFR-002 and can get the service throttled by Entra, taking down all of its outbound calls.
- **Correction:**
  - Force a refresh only for the exact token that received the 401, and only if that token was acquired before the 401 (never twice for the same token).
  - Add a per-client minimum interval.
  - Add a test: a downstream that always answers 401, 1000 calls, at most N token requests.

**M9. The access-token check rests on a false premise about ID tokens** [LIB]
- **Where:** SPEC-AUTH-003 §14: "Carries delegated scope, application roles or the application-token marker … An ID token has none of these". SPEC-AUTH-004 §11: PrincipalType from "`idtyp` (app) or presence of `scp`".
- **Rationale:**
  - Entra ID tokens can carry a `roles` claim for app roles assigned to the user [LIB].
  - When an API's audience equals a client ID that signs users in (for example a BFF and API sharing one registration), such an ID token passes the type check.
  - It then lands in application-token classification. If the eventual OQ-05 rule is "no `scp` plus roles means application", a user's ID token becomes a Service caller with roles.
- **Correction:**
  - Delete the "has none of these" sentence.
  - Require each profile to name a positive application-token discriminator (for Entra, `idtyp=app`, an optional claim that must be configured) rather than "absence of `scp`". Reject tokens that carry ID-token-only claims such as `nonce`.
  - Add "may an API audience also be a sign-in client ID?" to OQ-05, and add AC-003-07 variants with `roles`.

**M10. The BFF exclusion does not say what a BFF host can actually run**
- **Where:**
  - SPEC-AUTH-006 §5: "Browser-facing BFF endpoints … not covered (OQ-39)"
  - SPEC-AUTH-006 §12: anonymous marker "stops the service at start-up"
  - SPEC-AUTH-006 §12: "No configuration switch turns protection off"
  - SPEC-AUTH-012 §5
- **Rationale:**
  - This is correction 1 ("missing BFF rules"). It is recorded (CF-31, OQ-39), but its interim rule "BFF endpoints that receive a bearer token are covered" cannot be used.
  - A BFF host also has sign-in and callback endpoints that must be anonymous, so `AddUdpAuth`/`UseUdpAuth` either stops start-up or answers 401 to every browser call.
  - Outbound on-behalf-of needs an inbound bearer token, so a BFF gets nothing from SPEC-012 except workload calls.
  - The SRS names BFFs first among SDK users (1.2), and UC-005 makes the BFF an on-behalf-of caller.
- **Correction (no invented design):**
  - State in OQ-39, SPEC-002 and SPEC-006: "Under the interim rule a BFF host must not call `AddUdpAuth`/`UseUdpAuth`; it may use `AddUdpAuthCore` for workload calls only."
  - Raise OQ-39's level to "Blocks BFF adoption of the SDK", and add UC-002/UC-005 to its impact.

**M11. The approval register contradicts the specs for DP-03 and DP-09**
- **Where:**
  - Assumptions-Register §3: the DP-03 and DP-09 rows
  - Architecture-Analysis §3 diagram ("Compare iat with revocation time" before "Map claims")
  - Architecture-Analysis §6 risk 2
- **Rationale:**
  - In both rows the "Proposal" column still holds the old text: revocation before mapping, and "latest revocation time per subject", which is mutable. The "Reason" column holds the corrected proposal, so the real reasons are gone.
  - The architect is asked to approve DP-03 and DP-09 from this register. It shows two contradicting decision orders and two storage models.
  - The Architecture-Analysis flow still shows the old order that SPEC-007 §9 fixed.
  - This looks like a generator column mix-up.
- **Correction:**
  - Move the corrected text into "Proposal" and restore a reason for each row. DP-03: SubjectId is needed before the revocation check. DP-09: append-only entries need no atomic update.
  - Redraw Architecture-Analysis §3 in the SPEC-007 order and include the asserted-user step.

---

##### Nit

- **N1.** SPEC-008 §11/§16 and DP-11 never name the marker key. DelegationRevoked carries only "Grant identifier, delegate subject" (SRS 11.2), so the marker must be keyed by GrantId and compared with the GrantId held in the cache value. Say so.
- **N2.** Marker lifetime "twice `CacheSeconds`" (SPEC-008 §16) is safe only if `CacheSeconds` exceeds the longest resolver call including retries. State the rule as at least `CacheSeconds` + the longest pipeline time.
- **N3.** SPEC-008 does not say when a DelegationRevoked message is completed. Copy SPEC-011's rule: complete it only after the marker write worked.
- **N4.** SPEC-011 §8/§16 rely on "not completed, comes again", which is queue semantics. The transport is not fixed: the SRS mentions an outbox and the Event Hubs Schema Registry. With log-style checkpointing, a failed write must stop checkpointing instead [LIB]. Add this to OQ-16.
- **N5.** SPEC-012 §8 uses "Microsoft.Identity.Web or MSAL" in the core package, while Architecture-Analysis §4 keeps Microsoft.Identity.Web out of the core. Name the worker-safe packages (MSAL, or Microsoft.Identity.Web.TokenAcquisition) [LIB].
- **N6.** SPEC-009 §16 "scheduled job … returns the service's own identity as System (proposal)" is a design proposal with no DP entry. Register it or link it to an OQ.
- **N7.** SPEC-008's header check on anonymous health endpoints is not specified. State whether the header is ignored or refused there.

---

##### Do earlier fixes hold?

**Hold:**
- Channel-client fact (SPEC-004 §11)
- Test issuer only through `Auth.TestIssuer`, with a reserved name (DP-22)
- Background key loader (SPEC-003 §8)
- Interim rule for health with several issuers (OQ-23)
- Token acquisition reuses Microsoft libraries (SPEC-012 §8/§24)
- `iat` measurement (SPEC-011 §16)
- Lag defined per instance and receive-age health thresholds
- Append-only principle (DP-09 text)
- Request coalescing (SPEC-008)
- Workload token per client, on-behalf-of token per user
- Dependency-map corrections: 012→008, 004→011, 007→008, facade in 002
- TokenIdHash interim rule
- External default mode in SPEC-002
- Health-endpoint recognition rule (SPEC-006 §14)
- Header check at step 9, regardless of `Delegation.Enabled`
- `Revocation.Enabled = false` registers no consumer
- `CacheSeconds = 0` means cache off

**Partial:**
- BFF (M10)
- Acting-for refusal on all endpoints (M1)
- Workload 401 recovery (M8)
- Revocation layout (M4)
- DP-03 and DP-09 approval text (M11)
- Package cycle: recorded as open in OQ-02, which is correct

**Not in scope here:** correction 3, the preview release requirements. They live in 03-Implementation-Plan and 04-Backlog, which I did not review. Nothing in 02-Specifications contradicts a preview release; SPEC-001 OQ-22 allows unsigned internal publishing.

---

##### Not checked

- 03-Implementation-Plan, 04-Backlog and the template files.
- The Traceability Matrix beyond line 40.
- Open-Questions-Register lines 1–47 (summary table), except the hits found by search.
- The remaining parts of Conflicts-and-Ambiguities.
- The other files in 01-Requirements-Analysis.
- The SRS was read only through targeted searches, not in full.
- SRS figures (I had only the text extraction).
- Contracts of the other UDP SDKs.
- Every [LIB] claim against current Microsoft documentation or a real tenant: fallback policy scope, `InvokeHandlersAfterFailure`, the on-behalf-of audience rule, `roles` in ID tokens, managed identity and on-behalf-of, Event Hubs checkpointing, and the Microsoft.Identity.Web package split.
- No code, tests or pipelines were run.

Relevant files:
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-006-Endpoint-Protection.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-007-Permission-Authorization.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-008-Delegation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-003-Token-Validation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-011-Token-Revocation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-012-Outbound-Identity.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-014-Observability.md
- D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Assumptions-Register.md (DP-03 and DP-09 rows)
- D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Architecture-Analysis.md (§3)
- D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Open-Questions-Register.md (OQ-05, OQ-16, OQ-23, OQ-35, OQ-39)

## Reviewer: egm-structural

#### Structural review: `D:\1-Udp\IAM Sdk Specs V2\02-Specifications\`

**Verdict:** The structure passes, with 4 Major and 7 Nit findings. There are no Blockers. I read the persona, the standard, all 15 SPEC-AUTH files, the 4 index and matrix files, both registers, and the 3 earlier stage reports.

##### What checks out
- **Mandated sections:** all 15 specs have the 24 required headings, spelled exactly and in order (1 Specification ID through 24 Alternatives and Risks). Each has one H1, 24 H2s, and two H3s under Scope ("In scope" and "Out of scope"). No heading levels are skipped and every section has content. Where a section does not apply, it says so ("None owned by this specification", "No public types").
- **One owner per requirement:**
  - Each of the 63 SDK requirements is owned by exactly one spec. The per-spec counts add up to 63, matching Index line 3 and the Coverage Matrix.
  - The 96 ACs are consistent across the Index, the specs' section 18 tables and the Traceability Matrix.
  - SRS page numbers in each section 22 match the Traceability Matrix.
  - The 19 "Partially implemented" SS-IAM requirements in Requirements-Analysis.md match the Coverage Matrix "SDK share of Part A" table and each spec's section 22.
- **Dependency Map:** the arrows, levels and "Needed by" columns all agree with each spec's section 17. There are no cycles.
- **Links:** the relative links in each spec header (line 4) all resolve.
- **Open questions:** every question in the register whose affected requirements are named is listed in the section 23 of the specs that own those requirements.
- **The three corrections:**
  - **BFF rules:** present (006 and 012 section 5 plus OQ-39 in section 23, and a BFF entry in the Index Terms).
  - **Unchecked acting-for headers refused:** present (008 sections 8, 15, 16 and 21; 007 step 9; DP-12).
  - **Preview release:** not in the specs. See Major 4.

##### Major
1. **Risks are thin in every spec (section 24).** The standard's "Risks & Limits" requires failure modes, security implications, scalability limits and their mitigations. Each spec has one or two "Risk:" sentences.
   - No mitigation at all: 001, 002 ("UAT may have no acceptable issuer until OQ-19 is answered"), 004, 009, 013, 015.
   - Partial mitigation: 003, 005, 010, 011, 012, 014.
   - Scalability limits named elsewhere are missing from section 24. Examples: 012 section 16, the on-behalf-of cache "needs a size limit"; 014 section 16, a log flood; 011, the whole-set cache read; 008, resolver load.
   - None link to `D:\1-Udp\IAM Sdk Specs V2\03-Implementation-Plan\Risk-Register.md`.
   - **Correction:** split section 24 into "Alternatives" and a "Risks and limits" table (Risk | Kind: failure, security or scalability | Mitigation | Risk-Register ID).
2. **"Blocked" vs "Ready" is reported inconsistently.**
   - Specifications-Index.md line 5 says a requirement is "Blocked" if at least one open question stops full acceptance.
   - The Coverage Matrix marks requirements "Ready; confirm" even when a question's level is "Before X acceptance". Examples: FR-062 with OQ-23 ("Before FR-062 acceptance"), OBS-003 with OQ-34, FR-034 with OQ-20, FR-042 with OQ-28, FR-070 with OQ-36.
   - Rows already marked Blocked leave out such questions: FR-040 omits OQ-12, FR-052 omits OQ-30, FR-021 omits OQ-26 and OQ-27, FR-032 omits OQ-13, OQ-20 and OQ-21, FR-005 omits OQ-07 and OQ-08.
   - **Correction:** either redefine "Blocked" in the Index as "a question whose level starts with *Blocks*", or relabel the "Ready" rows as "Accept after OQ-nn". List every affected question in each readiness cell.
3. **Questions marked "All" are not traced to any spec.** OQ-24, OQ-31 and OQ-33 have affected requirements "All" but appear in no section 23.
   - OQ-24 directly changes 002 section 11 (refreshable settings; the `Auth.Logging.SuccessEvents` default) and 014 section 14 line 107 ("Default: off in PROD"). OQ-24's interim rule is "off everywhere unless set".
   - **Correction:** add OQ-24 to section 23 of 002 and 014. Add a line to the Index naming the questions that apply to all specs.
4. **The preview release has no anchor in any spec.**
   - US-045 (`04-Backlog\...\US-045-Preview-Release\Story.md`) lists "Related specifications: SPEC-AUTH-001". It requires packages "marked as preview and not for production", and release notes that list the missing features and the interim resilience values.
   - SPEC-AUTH-001 has no preview scope item, no preview version or marking rule in section 14, and no AC for it. Only section 12 (last bullet) covers "unsigned".
   - **Correction:** add a section 5 in-scope bullet and a section 14 rule for how a preview is marked. Add AC-001-07 for the release-note content. Then update the Index (001 to 7 ACs; 97 in total), the Coverage Matrix (NFR-006 row and the totals line) and the Traceability Matrix.

##### Nit
5. **Bold bullets.** Three out-of-scope bullets are in bold while every other bullet is plain: 006 line 35, 010 line 34, 012 line 36. Make them plain.
6. **Missing "Needs" entries.** 007 and 010 do not list SPEC-AUTH-002, though they use its settings (`Auth.Assurance.MinimumByPermission`, `Auth.AssertedUser.TrustedClients`) and its shared validator. 006 and 012 do list 002 for the same reason. Add 002 to both, or state that "Needs" means direct dependencies only. The levels in the Dependency Map do not change.
7. **AC numbering.** AC-004-10 (FR-010) comes after AC-004-09 (NFR-007), out of requirement order. Renumber it or note that it was appended.
8. **Section 22 "Design proposals used" follows no clear rule.**
   - Proposals cited in section 23 interim rules are left out: 003 omits DP-07, DP-17, DP-21; 006 and 009 omit DP-21; 008, 011 and 012 omit DP-02.
   - Others are listed without being cited in the text: 003 DP-06; 002 DP-14; 013 DP-09, DP-11, DP-18.
   - **Correction:** state one rule and apply it.
9. **ID families not explained.** The header on line 4 explains OQ, DP, TPL and TCN, but not DEP-, DR-, DEV- or VE-. Link `01-Requirements-Analysis/Dependencies-Analysis.md` and Requirements-Register.md.
10. **Goals and non-goals.** These are covered by "3. Purpose" plus "5. Scope" (In and Out of scope). This is acceptable under the mandated list. Add one line in the Index stating that mapping to the standard.
11. **Alternatives are present in all 15 specs, but often thin.**
    - Most rows reject an option only by citing a requirement ("Forbidden by FR-xxx").
    - Several design proposals with real choices have no alternatives in their own spec: DP-21 in 004, DP-22 in 002 and 015, DP-13 in 012, and the DP-03 decision order in 007 (only partly argued in its section 9).
    - **Correction:** add at least one design alternative for each of these, with a technical trade-off.

##### Files
- Persona: `C:\Users\lenovo\.claude\plugins\cache\egm\egm\0.2.0\agents\structural.md`
- Standard: `C:\Users\lenovo\.claude\plugins\cache\egm\egm\0.2.0\resources\document_standards\feature-spec-standard.md`
- Target: `D:\1-Udp\IAM Sdk Specs V2\02-Specifications\` (SPEC-AUTH-001 to 015, Specifications-Index.md, Specifications-Coverage-Matrix.md, Specifications-Dependency-Map.md, Specifications-Traceability-Matrix.md)
- Context:
  - `D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Open-Questions-Register.md`
  - `D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Assumptions-Register.md`
  - `D:\1-Udp\IAM Sdk Specs V2\01-Requirements-Analysis\Requirements-Analysis.md`
  - `D:\1-Udp\IAM Sdk Specs V2\05-EGM-Review\Stage-Reports\`

## Reviewer: egm-style

Style review (Mode: REVIEW): D:\1-Udp\IAM Sdk Specs V2\02-Specifications\

What I read: the persona file C:\Users\lenovo\.claude\plugins\cache\egm\egm\0.2.0\agents\style.md. In full: Specifications-Index.md and SPEC-AUTH-002, 003, 007, 008, 011 and 012. Sections 3–21 of SPEC-AUTH-001, 005, 006 and 013. A keyword search across all specs (should/may/could/some/just/normally/fast/quick and others) plus a terminology search, which also matched lines in 004, 010, 014, 015 and the matrices. No document standard was supplied. I did not review the quoted SRS text in sections 6 and 7.

Verdict: no Blockers. 7 Major findings, 9 Nit findings. Overall the prose is plain, short and direct, with almost no marketing language. The main problems are undefined terms, normative wording that can be read two ways, quantities that cannot be measured in acceptance criteria and edge cases, and one result described four different ways.

---

MAJOR

M1. Terms used everywhere but defined nowhere.
- Index "Terms" defines ADAFSA, UDP, BFF, TAMM and others. It does not define these core terms: "protected environment", principal types (User, Service, ExternalSystem), "application caller", PublicRead, acting-for, step-up, assurance level (Basic, Verified), workload token, OnBehalfOf/Forward, reason category, "verified acting-for context".
- "Protected environment" is used normatively in SPEC-AUTH-002 §12 and §14 ("in a protected environment") and in AC-002-05. Its meaning (UAT, PROD, DR, or an unknown name) can only be pieced together from §7, §12 and §16.
- Correction: add these terms to the Index Terms table. Define "protected environment" once: "UAT, PROD, DR, or any environment name the SDK does not recognise (DP-07)." Use that exact phrase throughout.

M2. "Stops the service" is ambiguous, and start-up failure is described four ways.
- The four forms:
  - "Start-up fails" (002 §14, 012 §14)
  - "does not start" (AC-002-02, AC-002-04)
  - "stops the service" (007 §12 "An endpoint that names an undeclared permission stops the service"; 007 §14 "an unknown name stops the service"; "Two permission markers on one endpoint stop the service")
  - "stops the service at start-up" (006 §12, AC-006-04)
- "Stops the service" can be read as shutting down a running service.
- Correction: use "start-up fails" everywhere, as the 002 §14 tables already do.

M3. "May" in normative text in SPEC-AUTH-007.
- §10: "An endpoint may carry one permission marker." This reads as permission, not as a limit. §14 shows the rule is "at most one".
  - Correction: "An endpoint carries at most one permission marker. Two markers fail start-up (§14)."
- §14: "`Auth.Assurance.MinimumByPermission` may name only declared permissions".
  - Correction: "must name only declared permissions".

M4. Acceptance criteria and test scenarios use quantities that cannot be measured.
- AC-013-01 "requests fail fast with 503". Define "fast", for example: "fail with 503 without calling the resolver while the circuit is open".
- AC-013-04 "many parallel requests". Give a number, for example: "N = 500 concurrent requests".
- 003 §21 "a very long token". Give a size above the header limit.
- 012 §16 "needs a size limit". Either give the limit or name the setting or open question that will set it.
- 012 §16 "A token near its end is renewed". Use the defined renewal window, or name the MSAL default.
- 003 §3 "short issuer outages" conflicts with the 24-hour key rule. Use "issuer outages up to `Auth.Keys.MaxCacheHours`".
- 013 §4 "a quick, clear refusal". Use "a 503 within the configured timeout".

M5. Edge-case bullets that give no expected result, or read like rules.
- 002 §16: "`UseUdpAuth` is called twice, or before routing." No result is given.
  - Correction: state the result, for example: "Second call: no effect. Before routing: start-up fails." Or name the open question.
- 007 §16: "The asserted user's level does not satisfy a requirement (OQ-27)." This reads as a rule, not a case.
  - Correction: "An asserted user meets a minimum-assurance requirement only through the TAMM client's own level: the asserted level is ignored (OQ-27)." Align the wording with the OQ-27 interim rule.
- Edge-case lists mix imperatives ("Compare without case", "refuse", "ask the resolver") with statements of fact.
  - Correction: use one pattern, "Case: result."

M6. Passive voice and missing actor on actions that need an owner.
- 012 §24: "Whether the workload identity is registered and federated there is open (OQ-35) and must be proven early."
- 011 §16: "Measure this in both tenants before DP-09 is approved (OQ-14)."
- 001 §12: "Release notes must say that packages are unsigned".
- Correction (CALIBRATE): name the actor and the point in time, for example: "The Auth SDK team proves OnBehalfOf in the External ID tenant before FR-032 acceptance."

M7. Inconsistent caller-type terms in SPEC-AUTH-007.
- The same group is called "Service or ExternalSystem" (§11, §15), "Others" (§9 step 8), "application callers" (OQ-27) and "a Service caller" (AC-007-08).
- Correction: define "application caller = Service or ExternalSystem principal" in the Index (see M1). Then use it in step 8 ("Application caller: 403") and in AC-007-08.

---

NIT

N1. Vague or informal wording in Purpose and Business Context:
- 012 §3 "the right token": use "the token selected by the client's mode (§9)".
- 012 §4 "Services call each other all the time": DROP.
- 005 §4 "react properly": use "react correctly" or name the actions.
- 002 §4 "setup must be short": point to NFR-008 or DROP.
- 011 §4 "lives about an hour": CALIBRATE by citing the token lifetime source, because the 60-minute retention depends on it.

N2. Unverified claims:
- 011 §16 "Entra tokens may carry an `iat` a few minutes before the real issue time".
- 003 §24 "the Microsoft libraries have their own limits for how long old keys stay usable".
- CALIBRATE: give the source, or label each as a hypothesis to measure, with the property or setting name.

N3. Informal verbs:
- "worked" (003 §11 "Last refresh worked"; 011 §8 "after the shared write worked"): use "succeeded".
- "403 wins" (007 §16): use "403 is returned".
- "themself" (008 §16): use "The user names their own person identifier as the acting-for party".

N4. Hard-to-read negative rule in 002 §14: "Negative or zero time values, except clock skew 0 and delegation cache 0 (cache off)".
- Correction: "A time value of 0 or less fails start-up. Exceptions: `ClockSkewMinutes` = 0 and `Delegation.CacheSeconds` = 0 (cache off)."

N5. Table readability:
- In 002 §11, the "Default" column holds rules, not values. Examples: Mode "OnBehalfOf in user context, otherwise Workload. For a client marked External…"; TestIssuer "DEV and TEST only…"; Resilience "Platform default". Move the rules to a "Notes" column.
- In 011 §11, the "Layout" and "Health thresholds" cells are paragraphs. Split them into separate rows. Also, "Readers read the lists of the retention time" is unclear: use "Readers read every per-minute list inside the retention window."

N6. Sentence stacking in 008 §8, Header check row: "Runs for every endpoint, also without a permission marker, at step 9 … It applies also when …".
- Correction: "Runs at step 9 on every endpoint, with or without a permission marker, and also when `Auth.Delegation.Enabled` is false. An unchecked context is refused (DP-12)."
- Also, the 008 §9 diagram uses "permission known?", which is not defined.

N7. Mixed reference forms:
- Bare numbers ("003, 004; guard here" in 002 §11; "in 012, 007 and 006" in 002 §14; 013 §9) sit next to full "SPEC-AUTH-0xx" links. Use full IDs.
- "correlation ID" (005, 014) vs "correlation identifier" (012 §5, AC-012-05, outside the quoted SRS text). Use "correlation ID".
- "start-up" vs "at start" (002 §20). Use "start-up".

N8. Index wording:
- Line 5 defines "Blocked", but the table column is "Blocking questions". Rename the column "Blocked by" or reword the definition.
- "Work can start with the interim rules" (line 5) differs from the Terms entry "Work can be merged with it, but not accepted". Use one wording.
- "4. The others, as needed." is vague. List the remaining specs, or say "in any order".

N9. Redundancy:
- 012 §11 repeats the OQ-35 interim rule almost word for word from §23.
- Correction: in §11 keep only "No client ID or tenant setting exists; see OQ-35 interim rule (§23)."

Files reviewed:
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\Specifications-Index.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-002-Configuration-and-Startup.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-003-Token-Validation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-007-Permission-Authorization.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-008-Delegation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-011-Token-Revocation.md
- D:\1-Udp\IAM Sdk Specs V2\02-Specifications\SPEC-AUTH-012-Outbound-Identity.md
- Sampled: SPEC-AUTH-001, 005, 006 and 013 in the same folder
