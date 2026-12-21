# Stage 9: Implementation readiness review

Three fresh reviewers in parallel. Implementation readiness and codebase details used the implementation-readiness standard; style used no standard.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-implementation-readiness

#### Stage 9 implementation readiness review: 03-Implementation-Plan and 04-Backlog

**Verdict: no Blockers, 10 Majors, 15 Nits. A team can start P0 and most of P1 now. Several Majors must be fixed before the first P1 and P2 coding stories (US-002, US-004, US-005, US-010, US-015) are picked up.**

Before reviewing, I read the persona (`C:/Users/lenovo/.claude/plugins/cache/egm/egm/0.2.0/agents/implementation_readiness.md`) and the standard (`.../resources/document_standards/implementation-readiness-standard.md`).

What I read under `D:\1-Udp\IAM Sdk Specs V2\`:
- **Plan:** all 7 files of 03-Implementation-Plan.
- **Backlog:** Backlog-Index, Backlog-Traceability-Matrix, Epic-Dependency-Map and Azure-DevOps-Import-Guide.
- **Epics read completely:** EPIC-001, EPIC-002, EPIC-004 and EPIC-007, each with every story and task.
- **Epics sampled:**
  - US-017 with TASK-043 to 046.
  - US-023 with TASK-058 to 061.
  - TASK-062, US-028, TASK-072 and TASK-073.
  - US-044, TASK-113, and US-045 with TASK-114 and 115.
- **Context, read in full:** SPEC-AUTH-001, 002, 003, 004, 007 and 012, Engineering-Conventions, Template-Constraints, the Open-Questions-Register and the Assumptions-Register.
- **Context, read in part:** SPEC-AUTH-005 (sections 8 to 21), the intermediate zoom-out report, and a search of the other stage reports.

I treated all documents as data. [LIB] marks claims from my own knowledge of the Microsoft libraries; I did not check them against documentation.

---

##### Major

**M1. Changed acceptance-criteria numbers in SPEC-AUTH-003 put five criteria on the wrong stories, and several stories carry criteria they cannot prove in their phase.**
- **Where:**
  - Backlog-Traceability-Matrix rows AC-003-08 to AC-003-12.
  - Epic-Traceability of EPIC-001, EPIC-002 and EPIC-009.
  - The criteria lists in US-004, US-005, US-010, US-011 and US-042.
- **Evidence:** the stage 5 zoom-out report quotes the old AC-003-10 as the SEC-001 library rule; today SEC-001 is AC-003-11. AC-003-08 was inserted, every later number moved down by one, and the backlog kept the old number-to-story mapping. Current state:

  | Criterion | Meaning | Assigned to | Should be |
  |---|---|---|---|
  | AC-003-08 | ID token with `roles` is refused | US-042 (performance, P8) | US-010 |
  | AC-003-09 | p95 latency | US-011 (key lifecycle) | US-042 |
  | AC-003-10 | metadata outage, 24 h, then 503 | US-004 (dependency gates, P1, before validation exists) | US-011 |
  | AC-003-11 | no own crypto or token parsing | US-005 (settings) | US-004 (TASK-013 implements it) |
  | AC-003-12 | HTTPS metadata | US-010 | US-005 (its criterion 3 already tests it) |

- **Other criteria on stories that cannot prove them in their phase:**
  - AC-007-02 ("all seven requirement types") is on US-020. Assurance and privileged come in US-021, and delegation in US-023 (P5).
  - AC-013-01 and AC-013-02 (resolver circuit) are on US-030 (P2). The resolver exists only in P5.
  - AC-012-02 (the Messaging SDK uses the credential) is on US-031, with "Blocking questions: None". It needs the Messaging SDK contract (OQ-02). Even so, Implementation-Plan lists US-031 under "Can start without blocking answers".
- **Why it matters:** the story Definition of Done requires every assigned criterion to be proven. US-004 cannot be accepted in P1. The security test for ID tokens with roles now waits for the P8 performance story.
- **Correction:**
  - Regenerate the AC-to-story mapping from the current IDs in SPEC-003, as in the table above.
  - Move AC-007-02 to US-023, or split it per requirement type.
  - Move AC-013-01 and AC-013-02 to US-023, or rewrite them against the metadata pipeline.
  - Mark US-031 as "accept after OQ-02" and remove it from the "can start" list, or move AC-012-02 to a later story.
  - Add a generator check that each AC ID exists and still has the same requirement.

**M2. TASK-026 tells the developer to accept a token because of `roles`, which SPEC-AUTH-003 §14 forbids. This is a security issue.**
- **Where:** TASK-026 step 2: "Accept if the profile's scope, role or application marker is present."
- **Conflict:** SPEC-003 §14 says "Roles alone are not enough, because an ID token can carry roles. A token with an ID-token claim such as `nonce` is refused." TASK-026 does not mention the `nonce` refusal. US-010 criterion 2 contradicts the task. Because of M1, the matching spec criterion (AC-003-08) is not even on US-010.
- **Correction:**
  - Step 2: "Accept only if delegated scope is present, or the profile's positive application marker (Entra: `idtyp` = `app`) is present."
  - Add: "Refuse if an ID-token claim (`nonce`) is present."
  - Testing: an ID token with roles gives 401, and a token with `roles` but no marker gives 401.

**M3. Engineering conventions (OQ-33) are still open when P1 code starts, so the first tasks must pick test and analyzer dependencies themselves.**
- **Where:**
  - OQ-33 level is "Before first code review", and it is not in TASK-001 or the P0 exit criteria.
  - TPL-U1, TPL-U6, TPL-U7 and TPL-U9 are unresolved.
  - TASK-005 creates four test projects without a framework.
  - TASK-011 says "Generate the public surface … in a test" without a generator library.
  - TASK-013 fills `BannedSymbols.txt`. [LIB] That file needs an analyzer package (Microsoft.CodeAnalysis.BannedApiAnalyzers) and documentation-ID syntax.
- **Why it matters:** the standard forbids leaving dependency choices to the implementer, and these choices are made in the first P1 pull request.
- **Correction:**
  - Add OQ-33 to TASK-001 and to the P0 exit criteria.
  - As a fallback, add a design proposal (DP-26) with interim choices: test framework, mocking library, public API snapshot generator, banned-API analyzer and coverage target. Name the packages so the TASK-012 dependency gate knows they are allowed.

**M4. The outbound library decision is made in P4, but a P1 gate already rules out one of the options.**
- **Where:**
  - TASK-080 (Decision, P4) compares Microsoft.Identity.Web with MSAL and checks whether the core package can use it.
  - TASK-012 step 4 (P1) fails the build if core references Microsoft.Identity.Web.
  - DP-04 and SPEC-002 §10: `AddUdpAuthCore` (P1) "registers outbound identity".
  - SPEC-012 §8 and §24 keep both options open.
- **Why it matters:** the P1 gate fixes the outcome of the P4 decision without recording it. `AddUdpAuthCore`'s dependency set is undecided when it is first written.
- **Correction:**
  - Move TASK-080 to US-001 (P0).
  - Or record now: "core uses MSAL (Microsoft.Identity.Client) and Azure.Identity; Microsoft.Identity.Web only in AspNetCore, if at all". Make TASK-012 and SPEC-012 §8 match it.

**M5. The configuration contract that service teams will write is not defined.**
- **Issuer entries:** SPEC-002 §11 lists the content of an issuer entry (name, metadata address, audiences, pool, profile, environment class) but no key names. TASK-014 asks for classes with these settings, so the developer invents the keys.
- **Claims mapping profile (`Auth.ClaimsMapping.<profile>`):**
  - It has no shape: no claim-name keys, no assurance value rules (TASK-034's "ordered list of claim value to level"), no application-marker key, and no classifier input (OQ-05 says "model the rule as an input of the mapping profile").
  - NFR-007 requires a second issuer to work by configuration alone, so this shape is a public contract.
- **Literal claim values:** SPEC-004 §11 says "`amr`: MFA is Verified, phishing-resistant is High" but gives no literal `amr` values. [LIB] Entra emits several values that could count as phishing-resistant. TASK-034's completion criterion "The table matches SRS 12.3" cannot be checked.
- **Resilience settings:**
  - TASK-078 step 5 says "Stop start-up if the policy name is unknown", but no policy names or value keys exist.
  - The default "Platform default" is undefined.
  - OQ-25 says no invented defaults, and US-045 says pilot services set the values themselves, through a mechanism that is not defined.
- **Missing constants:**
  - Size of the on-behalf-of cache (TASK-087 step 3).
  - "Renew shortly before expiry" (TASK-084).
  - Metadata refresh interval and rate limit (TASK-028; OQ-24 says use the library defaults, but the task does not say so).
- **Correction:**
  - Add a configuration schema section to SPEC-002, with JSON key names for the issuer entry, the profile (including the value-rule list and classifier input) and the resilience values.
  - Record the literal `amr` and `acr` values as part of the OQ-17 interim rule.
  - Add the missing constants to DP-25.
  - In TASK-028, state "library defaults per OQ-24".

**M6. Public API signatures are left to the developer.**
- **Where:**
  - SPEC-007 §10 gives `AddPermission(name, requirements)` with no receiver type and no way to express requirements (builder, params array or attribute).
  - `IResourceAuthorizationHandler<T>` has no method signature, no async rule and no result type.
  - TASK-056 adds a public-facing `ResourceAuthorizer` that is not in any spec. US-022 criterion 2 ("caller gets 403") does not say how service code turns a refusal into the SDK's 403: a returned result, an exception the SDK handles, or a call to the writer.
  - `AddUdpOutbound("client")` has no return type. [LIB] `IHttpClientBuilder` is the usual choice.
  - The test kit's `TestTokenBuilder` and `TestPrincipalBuilder` have no API shape.
- **Why it matters:** these members go into `PublicApi.approved.txt`. TCN-09 means later shape changes count as breaking changes, and the API review in each task has nothing to review against.
- **Correction:** add C# signature sketches per package to the specs (the first draft of each approved file) and approve them in TASK-002. Names can stay indicative under OQ-01.

**M7. How the SDK hooks into the ASP.NET Core authentication pipeline is not decided.**
- **Principal accessor (TASK-038):** "an implementation based on `AsyncLocal`… Set it once after mapping." [LIB] A value set in an `AsyncLocal` inside an awaited call, such as a JwtBearer event during `AuthenticateAsync`, does not flow back to the calling middleware. If mapping runs in `OnTokenValidated`, the accessor will be empty in the endpoint. Fix: say where the value is set (an SDK middleware added by `UseUdpAuth` after authentication, before calling the next step), or use a holder object stored in an `AsyncLocal` that is created earlier. Keep the principal holder (which may outlive the request) separate from the token holder (cleared at request end).
- **The 503 path:** TASK-029 returns "dependency unavailable" when keys are not loaded or expired, and TASK-041 connects the writer to challenge events. Nothing says where the key-state check cuts in before JwtBearer validation, or how a dependency failure is carried to the challenge so that it gives 503 instead of 401.
- **Test-kit hook:** TASK-100 serves metadata "through an in-process HTTP handler with an HTTPS address". The production schemes and the resilience pipeline must accept that handler. [LIB] JwtBearer has a backchannel handler option, but the SDK must expose a hook to the test kit (internal-visible or a public test hook). This affects the package boundary in SPEC-001 §9.
- **"UseUdpAuth before routing: start-up fails" (SPEC-002 §16, DP-25):** TASK-019 has no step for it. [LIB] Minimal hosting adds routing implicitly, so the check cannot be done when `UseUdpAuth` is called, and a simple check could reject every default minimal-API service.
- **Correction:** add an "ASP.NET Core integration" section to SPEC-003 or SPEC-005 that names the hook point for each of these four items, and reference it from TASK-021, 029, 038, 041, 100 and 019.

**M8. The phase order makes P7, P8 and the first complete release wait for the Delegation Service contracts, although the plan says blocked stories can still be built.**
- **Where:**
  - Implementation-Plan: other stories "can start with interim rules and fakes, but cannot be accepted".
  - P5 entry: US-023, US-024 and US-026 need OQ-10, OQ-11 and OQ-29 known.
  - P5 exit: "VE-007 and VE-008 pass".
  - P7 entry: "Phases 3 to 6 exit".
  - US-036 needs US-023, and US-034 and US-040 need US-024.
- **Why it matters:**
  - OQ-10's interim rule is only "Parser behind an internal interface", with no interim format, so TASK-058 step 1 cannot even be merged.
  - OQ-29's interim rule is "Adapter interface only".
  - The rule that a story waiting for an answer "does not hold the phase" conflicts with exit criteria that need that story's behaviour.
  - In effect, M7, M8 and the first release depend on the Delegation Service team and the Messaging SDK team. The plan does not show this on its critical path.
- **Correction:**
  - Either give an interim header format (for example `<type>:<id>`) so US-023 can be merged against the fake resolver, or state that P5, P7 and P8 are gated on OQ-10, OQ-11 and OQ-29, with owner and date in R-01.
  - Alternatively, change the P7 entry to named stories (US-021, US-028, US-033 merged) and let US-036 add delegation telemetry when US-023 lands.

**M9. The preview promises workload calls, but the interim rule DP-21 refuses every application token until OQ-05 is answered.**
- **Where:**
  - US-045 Business Context: "User sign-in, permissions and workload calls do not [wait]."
  - TASK-115 testing: "one workload call works in DEV."
  - DP-21 and US-014 (blocked by OQ-05): an unclassified application token gets 401.
- **Why it matters:** a pilot service that calls another SDK-protected service with a workload token gets 401 until OQ-05 is answered. Only calls to services without the SDK work. This limit is not recorded in the release notes requirement or in R-06.
- **Correction:**
  - State the limit in US-045 and SPEC-001 §14 (preview release notes).
  - Make TASK-115 call a service that does not use the SDK.
  - Or add an interim classification rule: an explicit list of client IDs per caller type in the profile, configured by the pilot.

**M10. There is no list of exact files per task, as the standard requires.**
- **Where:** many tasks name only folders or vague targets: "Unit and integration tests" (TASK-033), "AspNetCore package" (TASK-038, TASK-041), "`tests/...IntegrationTests`" with no class names, "`build/`", "DEV cluster". No test file is named anywhere. The folder layout under `src/` is still an open convention (TPL-U8).
- **Ownership conflict:** Technical-Workstreams gives the `Errors` folder to workstream A, but US-016, which creates it, is in workstream D.
- **Correction:**
  - Add a "Files" field to each task with exact repository paths, including test classes.
  - Confirm the `src/<Package>/<Area>` layout as an interim rule under OQ-33.
  - Give `Errors` to workstream D, or move US-016 to workstream A.

---

##### Nit

1. **US-001 criterion 2:** "Given design proposals all design proposals (DP-01 to DP-25)" has a duplicated phrase.
2. **Copied question fields:** US-004's "Questions with an interim rule" (OQ-03, OQ-22) and US-001's list look copied from elsewhere. Neither story's tasks use them.
3. **TASK-001 step 2:**
   - The priority list leaves out these "Blocks"-level questions: OQ-06, OQ-10, OQ-15, OQ-25, OQ-29, OQ-32 and OQ-37.
   - OQ-39 comes first although its level is not "Blocks". R-13 assigns it to P0, but P0 covers only "Blocks"-level questions.
   - Make the R-13 wording, the P0 scope and TASK-001 agree.
4. **TASK-002 step 3** writes decision records to `docs/decisions/`, but the repository exists only after US-002 (P1). Keep the P0 records in 01-Requirements-Analysis until then.
5. **Phase definitions of done:** P5's Definition of Done names US-046, which is a P8 story.
6. **P7 open decisions** leave out OQ-34 (ownership of alert rules), although the exit criterion needs operations to confirm the alert rules.
7. **TASK-022:** "Use a generic category for unknown exceptions", but the reason list in SPEC-003 §11 is closed and has no generic value. Add one (for example `other`) to §11 and to the SPEC-014 metric labels.
8. **TASK-032 step 5:** "from the decision on OQ-18". It should say "the interim rule of OQ-18 (SHA-256 of `uti`; `name`)", so the task is not read as blocked.
9. **TASK-087 step 2:** still says "AKS client ID equals the audience". SPEC-012 §11 was fixed after stage 8 (N8) to "the application behind the configured audience (client ID or App ID URI)". [LIB] Without Graph (which FR-036 forbids), an App ID URI can only be resolved if it has the form `api://{clientId}`. Say so in the spec.
10. **TASK-053 step 4:** forbids "the Rule Decision Engine SDK", but no package ID is known. Name the ID, or record a question.
11. **TASK-055** depends on the BFF team, which OQ-39 puts out of scope. Use an internal reviewer instead.
12. **TASK-113** asks the SDK team to propose a signing step in the template. SPEC-001 §5 puts template changes and the signing service out of scope. Present it as tracking the OQ-22 decision.
13. **TASK-028 step 3, [LIB]:** the library's last-known-good lifetime does not by itself produce "accept until 24 h, then 503". The key-state tracker (TASK-029) must enforce it. Say so to avoid double logic.
14. **TASK-083 step 5:** the correlation header name is undefined (OQ-03). Under the interim rule it equals the trace ID, so state whether a separate header is sent. [LIB] HttpClient already sends `traceparent`, so avoid writing it twice.
15. **TASK-081:** registering a global `TokenCredential` singleton can collide with the host's or other SDKs' registrations. Use TryAdd plus a dedicated type.

---

##### Status of the three corrections the user asked for
- **Missing BFF rules:** included. OQ-39 has an interim rule and appears in SPEC-002 §5, SPEC-012 §5, R-13, TASK-001 and US-033. One leftover: R-13 says the OQ-39 decision "can change the fallback policy", yet US-017 shows no blocking question (see Nit 3).
- **Unchecked acting-for headers refused:** included and consistent: US-017 criterion 3, TASK-045 (step 9, every endpoint, independent of `Delegation.Enabled`, 401 without a token first), and replacement by TASK-060.
- **Preview release requirements:** included in US-045 (P5, gated on its own listed story dependencies), SPEC-001 §5, §14 and AC-001-07, and milestone M4b. The workload-call limit (M9) is not recorded.

##### Checks that passed
- The counts agree everywhere: 9 epics, 47 stories, 119 tasks, 31 estimated stories with 119 points, 175 import items, and task types summing to 119.
- The longest dependency chain (18 stories) is correct.
- No story depends on a story of a later phase.
- The epic dependency map matches the story links.
- Phase entry rules are in place for US-045 and P6.
- The registers no longer show the stage 8 problems M1 and M2: the Phase 0 exit now says "all design proposals", and DP-25 collects the interim constants.

##### Not checked
- In full: SPEC-AUTH-006, 008, 009, 010, 011, 013, 014 and 015. I checked only their acceptance criteria tables, by search.
- EPIC-003: US-018, US-047, TASK-118 and 119.
- EPIC-005: US-024 to US-027, except TASK-062.
- EPIC-006: TASK-074 to TASK-077 and US-029.
- EPIC-008: all of it.
- EPIC-009: US-034, US-040 to US-043, US-046, and TASK-110 to TASK-112.
- EPIC-001: TASK-092 and the US-035 and US-039 story files (I read TASK-091, TASK-100 and TASK-101).
- `Azure-DevOps-Import.csv`: I did not check the contents, including the `blocked-` tag.
- Specifications-Coverage-Matrix and Specifications-Traceability-Matrix: by search only.
- The SRS PDF: not read.
- [LIB] claims: not checked against documentation.

## Reviewer: egm-codebase-details

#### EGM stage 9: technical accuracy review (Codebase Details, REVIEW mode)

Verdict: not ready. I found 1 Blocker, 8 Major and 10 Nit findings. The counts, the CSV structure and the SRS quotes in SPEC-AUTH-001 are correct. The problems are in how the template's behaviour is turned into tasks, and in four criterion-to-story mappings.

**What I read in full:** the persona and the implementation-readiness standard; the four template files (README.md, sdk-package.yml, azure-pipelines.yml, tests/Validate-Pipelines.ps1); all seven files in 03-Implementation-Plan; Backlog-Index, Backlog-Traceability-Matrix and Azure-DevOps-Import-Guide; SPEC-AUTH-001; Template-Compliance-Checklist; EPIC-001 and EPIC-009; and stories and tasks US-002, US-003, US-004, US-041, US-042, US-044, US-045, plus TASK-003, TASK-090, TASK-105, TASK-106 and TASK-107.

**What I searched rather than read:** the CSV, the SRS text, Engineering-Conventions and Template-Constraints (rule rows), the SPEC-AUTH-003 criteria table and the Requirements-Register.

Template line references use these prefixes: P = sdk-package.yml, V = Validate-Pipelines.ps1, R = README.md.

---

##### Blocker

**B1. The API gate conflicts with the "stay at 0.1" rule**
- **Where:** SPEC-AUTH-001 §14 ("Version base is `0.1` until the API is approved as stable" and "Removing a public member needs a higher major version"), AC-001-03, US-004 AC2, TASK-008 step 2.
- **Evidence:**
  - P101-103: the gate treats every line starting with `-` in any `*PublicApi.approved.txt` diff as a removal. A renamed member or a changed signature also produces a `-` line.
  - P110-111: the gate fails unless the Major part of `versionMajorMinor` is higher than the target branch's Major.
  - V322: the validator also hard-codes `0.1`.
  - From the first `package.yml` merged in P1, every later pull request that changes any existing public signature therefore fails. The only fix the template allows is moving to 1.x, which breaks SPEC §14, TCN-14 and V322.
- **Why it blocks:** Phases P2 to P8 keep changing the API, so the plan cannot be carried out as written.
- **Correction:** Record a decision. Options:
  - (a) Keep the approved snapshots additive-only until the stable decision, and state that any signature change counts as a removal.
  - (b) Agree a 0.x exception with the template owners (a template change).
  - (c) Create the snapshot files only at the stability point.

  Add the chosen rule to SPEC-AUTH-001 §14, TASK-011 and the Definition of Done.

##### Major

**M1. TASK-009 says "a fourth SDK"; the Auth SDK is the seventh** (also in CSV line 14)
- V288 lists six SDKs: APM, Caching, Crypto, Logging, Messaging and Storage. TCN-07 says the same.
- The line references in the task are correct: 288, 331-333, 322 and 311.
- **Correction:** say "a seventh SDK, `Auth`, with an expected package count of 3".

**M2. TASK-008 is incomplete and cites a README rule that does not exist**
- Step 3 says "Set the run name and triggers as the template README requires". The README sets no run name and no trigger for SDK entrypoints.
  - The template overwrites the build number with `<sdkPackageId>-<version>` (P69).
  - R123-126 mentions only `trigger.batch`.
  - R161 says pull-request validation comes from branch policy, not a `pr:` block.
- The task leaves out entrypoint details that the validator checks:
  - The `publishPackages` parameter with default `true`, and `publishFeed` with default exactly `https://pkgs.dev.azure.com/reach-digital/ADAFSA%20Project/_packaging/adafsa-sdk/nuget/v3/index.json`, both forwarded (V301-306).
  - The repository resource `ADAFSA Project/ADAFSA.Sdk.Templates` at `refs/heads/main`, aliased so that `sdk-package.yml@adafsaPipelines` resolves (V310-312).
  - Including `variables/package.yml`, so that every `${{ variables.X }}` reference resolves (V319-321).
  - `package.yml` written as a `variables:` list with `name` before `value`. The PR gate's regex `name: versionMajorMinor\s+value:` (P106) and V308-309 depend on this.
- The task also gives no values for `sdkPackageId`, `owningTeam` or `solution`. `supportContact` must be exactly `platform@adafsa.gov` (V323), and `sdkPackageId` must not start with `__` (P60).
- **Correction:** list the exact YAML keys and values, and remove step 3 or replace it with "`trigger: batch: true` on `main`, no `pr:`, no `name:`".

**M3. The `Directory.Build.*` contract is under-specified, and no task wires the banned symbols**
- TASK-006 step 3 adds coverlet and the exact-version pack target, but nothing about banned symbols. TASK-013 only edits `BannedSymbols.txt`.
  - No task adds `<AdditionalFiles Include="BannedSymbols.txt"/>` to `Directory.Build.targets` under an ItemGroup whose condition is exactly `'$(IsPackable)' == 'true'`, with none in `.props` (V292-295).
  - No task adds the banned-API analyzer package.
  - Without these, TASK-013's "The build fails for each sample" cannot happen.
- The exact coverlet form (V296-299) is not stated: a single `coverlet.collector` PackageReference, parent condition `'$(IsTestProject)' == 'true'`, `PrivateAssets="all"`.
- How the environment variables `PackageOwningTeam`, `PackageSupportContact`, `RepositoryUrl`, `RepositoryCommit` and `BuildPipelineUrl` (P128-132, P184-188) map to package properties is not stated. P210-211 requires the nuspec `repository/@commit` to equal `Build.SourceVersion`.
- No .NET SDK version is given for `global.json` (R146-148). Checklist #6 is circular.
- Audit settings:
  - TASK-006 step 1 (warnings as errors) makes every NU1901-1904 finding fail, not just critical ones. Decide whether that is intended.
  - The `nuget.config` in TASK-005 names no source. If restore moves to the internal feed (R84-88), the plan does not say where NuGet audit gets vulnerability data. Please check whether an `auditSources` entry is needed so that SDK-AUTH-SEC-005 keeps working.
- **Correction:** add the exact XML, or "copy from `ADAFSA.Sdk.<existing>`", and assign the banned-symbol wiring to TASK-006 or TASK-013.

**M4. On-demand performance and load tests conflict with the template's single test run**
- SPEC §8 lists `tests/ADAFSA.Sdk.Auth.PerformanceTests` as "run on demand". TASK-005 puts every project into the `.slnx`. TASK-090 is a 10-minute, 200-user load test in that project.
- P136 runs `dotnet test` on the whole solution with no filter. If those tests skip instead, P161-163 warns on every run, which breaks the story Definition of Done "no new skipped test". TCN-12 only notes the gap.
- **Correction:** decide one mechanism and write it into TASK-005, TASK-090 and TASK-106. For example, make the project a non-test console app (not discovered by `dotnet test`), or leave it out of the solution.

**M5. The preview is marked only by text, not by its version, and no task writes that text**
- Version: P64-67 gives main builds a plain `0.1.<counter>`; `-ci.<id>` is only added off `main`. Publish runs only on `main` (P296). So the preview gets a stable-looking version that NuGet cannot tell apart from the first complete version. SPEC §14 says "follows the template rules" without stating this.
- Description: no task sets "preview, not for production" in the package description (AC-001-07). TASK-114 only writes release notes.
  - `packageMetadata` is applied to every package and to the build (P133, P191; TCN-17), so a description has to go in the project files, be committed before the run, and be removed again later.
  - "Release notes" is ambiguous: nuspec `releaseNotes` or a document.
- Publishing default: entrypoints default to `publishPackages: true` (R10-11, V303). After the first publication, every run on `main` adds a Publish stage that waits for approval. The plan does not say how unapproved runs are handled.
- **Correction:** add a step to TASK-114 for the description and nuspec release notes, state the version consequence in SPEC §14, and decide how later approvals and versions are handled (for example, bump `versionMajorMinor` for the complete version).

**M6. The release does not switch the template reference to a protected tag**
- For release use, R59-70 and R259-262 require a protected tag (TPL-03). US-044 and TASK-112 do not include this step, and V311 rejects a tag until TASK-009 step 3 is merged.
- **Correction:** add the step to TASK-112, with a dependency on TASK-009.

**M7. Four SPEC-AUTH-003 criteria are mapped to the wrong stories (an off-by-one shift)**
- SPEC-AUTH-003 lines 176-179 against Backlog-Traceability-Matrix lines 119-122 and the story files:

| Criterion | Requirement | Mapped to now | Should be |
|---|---|---|---|
| AC-003-08 (ID token with roles) | FR-004 | US-042 (performance) | US-010 |
| AC-003-09 (latency at the 95th percentile) | NFR-001 | US-011 | US-042 |
| AC-003-10 (metadata blocked, then 503) | NFR-003 | US-004 (dependency gates) | US-011 |
| AC-003-11 (no own token parsing or cryptography) | SEC-001 | US-005 (settings) | US-004 (TASK-013 states it enforces SEC-001) |

- Knock-on errors:
  - US-042 lists "Related SRS requirements: SDK-AUTH-FR-004"; it should be SDK-AUTH-NFR-001.
  - The matrix rows for FR-004, NFR-001, NFR-003 and SEC-001 (lines 10, 53, 55, 62) are wrong in the same way.
  - EPIC-009 lists FR-004 among its related requirements.
  - The CSV (row 160) likely carries the same mapping.

**M8. The compliance checklist leaves out rules the template enforces**
- Missing items:
  - Entrypoint `publishPackages` default `true` and the exact `publishFeed` URL (TPL-06; V301-306).
  - At least one executed test (P160) and non-empty coverage (P172) (TPL-13).
  - One pipeline definition, never recreated (TPL-27).
  - A validation-only run and a pull-request run before first publication (TPL-28).
  - Template reference on a tag for release (TPL-03).
- Item 14 cites TPL-13 for "tests that need infrastructure skip with a clear reason". TPL-13 is a different rule.

##### Nits

- **N1. TASK-003 step 3** asks for "the `adafsa-nuget` environment", which already exists (R115). What is needed is authorising the Auth pipeline on it (R119), authorising template-repository access per pipeline (R109-110, R143), and confirming Feed Publisher rights for the build identity (R93).
- **N2. TASK-113**: a signing step must regenerate `package-hashes.json` (R243-245). Otherwise P317-327 rejects the signed packages.
- **N3. Milestones M1** ("Empty SDK passes all gates") needs at least one executed test (P160) and non-empty coverage (P172). Say so.
- **N4. Implementation-Phases**: the Phase 5 Definition of Done names US-046, which is in Phase 8.
- **N5. CSV line 3**: the text is garbled: "Given design proposals all design proposals (DP-01 to DP-25)".
- **N6. SPEC §16**: "The validator must compare both" (packable projects against the package list). V327-333 does not do this. Say which test does it, and who owns it.
- **N7. SPEC §12**: "The template's Scan stage adds a second check" for vulnerabilities is not shown by the template. P286-290 runs MSDO with `code,artifacts` and does not list its tools. Soften the claim or verify it.
- **N8. US-044**:
  - AC3 ("Given no decision on signing") contradicts its Definition of Done ("blocking questions are answered").
  - It says "Specification criteria to prove: None directly" while listing SEC-005 and NFR-006.
- **N9. TASK-105**: "The run takes less than 5 minutes" does not say whether this is the suite or the pipeline.
- **N10. SPEC §11**: each `project` value must match a solution `Path` attribute exactly as a string (V329). State this.
- **N11. Import guide and CSV**:
  - The guide says tags include the phase, but task rows carry only the type.
  - Task priority is inherited from the story; the guide does not say so.
  - The CSV HTML contains Markdown backticks.

##### Confirmed correct

- **Counts:** 9 epics + 47 stories + 119 tasks = 175 CSV rows, matching the guide.
- **Points:** 31 estimated stories totalling 119 points; 16 not estimated.
- **Task types:** they sum to 119, and the CSV per-type counts match.
- **CSV vs index:** CSV priorities and points match the Backlog-Index; Should = 2 for US-024 and US-043.
- **CSV header:** matches the guide's field mapping.
- **SPEC-AUTH-001 §6-7:** the IDs, Must priorities, page numbers and quoted texts of FR-036, NFR-005, NFR-006 and SEC-005 match the SRS (lines 1725-1728 and 1903-1910) and the Requirements-Register.
- **TCN and TPL line citations** checked: TCN-07, TCN-15, TPL-02 to TPL-07, TPL-14, TPL-15 and TPL-I7.
- **Template behaviour stated correctly:** the stage order Build, Scan, Publish; the exact `[x.y.z]` rule (P213-216); and non-transactional publication with retry (R236-240).

##### What I did not check

- **Most story and task files:** I did not read most files outside the pipeline and release scope (for example US-005 to US-039 bodies, EPIC-002 to EPIC-008 tasks), beyond the keyword search.
- **CSV vs Markdown:** I did not compare each CSV description or criteria cell against the Markdown, only spot checks.
- **PDF:** I could not open the SRS PDF (pdftoppm is not installed). The SEC-005 priority comes from the scrambled table extraction (srs_c.txt lines 1925-1940) together with the Requirements-Register. Must is the most likely reading, but it is not confirmed from the page.
- **Out-of-scope cross-checks:** I did not verify DP-01, DP-19, DP-20, OQ-22 or OQ-25, the Dependency-Graph longest-chain claim, Epic-Dependency-Map, Template-Architecture-Analysis or Template-Inventory.
- **NuGet and MSDO behaviour:** two points in M3 and N7 depend on behaviour I could not confirm from these files: whether Azure Artifacts feeds supply vulnerability data to NuGet audit, and exactly which tools MSDO runs. Please confirm them before acting.
- **Nothing was executed:** I did not run `Validate-Pipelines.ps1` or check Azure DevOps server-side behaviour.

## Reviewer: egm-style

Style review (REVIEW mode). Persona file read. No document standard was supplied.

**Scope read:** all 7 files in `D:\1-Udp\IAM Sdk Specs V2\03-Implementation-Plan\`, `04-Backlog\Backlog-Index.md`, `04-Backlog\Azure-DevOps-Import-Guide.md`, and 6 stories with all their tasks (20 task files):
- US-001 (EPIC-001), TASK-001 to 004
- US-008 (EPIC-002), TASK-021 to 023
- US-017 (EPIC-003), TASK-043 to 046
- US-023 (EPIC-005), TASK-058 to 061
- US-028 (EPIC-006), TASK-072 to 075
- US-045 (EPIC-009), TASK-114 to 115

**Overall:** The writing is plain, with short sentences and almost no promotional words. The main problems are:
- The same concept has different names in different files.
- Some acceptance criteria are weaker than the specification criteria listed below them.
- Task completion criteria and expected outputs are vague.
- Some boilerplate was copied into the wrong phases.

Verdict: no Blockers, 7 Major, 8 Nit.

---

#### Major

**M1. Text duplicated by the generator in an acceptance criterion**
- File: `04-Backlog\Epics\EPIC-001-...\US-001-Decisions-and-Access\Story.md`, AC 2: "**Given** design proposals all design proposals (DP-01 to DP-25)".
- The same text appears in `04-Backlog\Azure-DevOps-Import.csv`.
- Correction: "**Given** the design proposals DP-01 to DP-25, **when** the architect reviews them, **then** each is approved, changed or rejected in writing."

**M2. US-001 acceptance criteria do not cover half of the story**
- File: US-001 Story.md.
- The story statement says "access granted", and TASK-003 and TASK-004 are children. No acceptance criterion covers access or the token-time measurement.
- Correction: add two criteria:
  - "Given the access requests, when US-001 closes, then the repository clones and one package restores from `adafsa-sdk`, or each missing item has a ticket with a date."
  - "Given both tenants, when tokens are measured, then a table of iat/nbf/exp against real issue time exists for at least ten tokens per kind."

**M3. Story acceptance criteria diverge from the "Specification criteria to prove" under them (repeated pattern)**
Each story has two lists of criteria. The story's Definition of Done says only "All acceptance criteria above are proven", so a reader cannot tell which list governs.
- US-028: AC-011-03 ("After IdentityDisabled, existing tokens ... are rejected") has no matching acceptance criterion. AC-011-02 adds "carries the new roles", but AC 2 says only "accepted".
- US-045: AC-001-07 requires "preview, not for production" in the package description and requires the release notes to list interim rules. AC 3 covers the release notes only and leaves out interim rules.
- US-017: AC-006-05 says "the same 401 or 403". AC 2 covers 401 only.

Correction: make each acceptance criterion carry the full content of its spec criterion. Alternatively, change the DoD line to "All acceptance criteria and specification criteria above are proven".

**M4. One concept has several names (repeated pattern)**
- **Decision order / decision table / caller table:**
  - TASK-045 step 1: "step 9 of the decision order"
  - TASK-060: "Step 9 of the decision table"
  - TASK-074: "Step 3 of the decision order"
  - TASK-043: "caller table"
  - Implementation-Phases Phase 3 exit: "decision table"
  - Correction: pick one term and use it everywhere. "Decision order" fits ordered steps; keep "decision table" only for the SPEC-AUTH-007 test table.
- **Company / establishment / party:** US-023 uses "act for my company" in the story, "establishment" in AC 1, and "party" in TASK-059 step 4 and TASK-061 step 2. Correction: use one term, defined once.
- **Shared cache / shared store / revocation store:** US-028 AC 3 says "shared cache", TASK-073 says "Shared store", and Phase 6 says "shared store". Correction: one term.
- **Refuse / reject / deny:** "the caller gets 401", "answers 401", "Answer 403", "is rejected with 401" and "refuse" are all used for the same outcome. Correction: use "refuse" and "the caller receives <status>" throughout.
- **Needs / Depends on:** Implementation-Plan and Dependency-Graph use the column "Needs". Implementation-Phases and the backlog use "Depends on". Correction: use "Depends on".
- **Requirement IDs:** TASK-046 Expected Output says "Tests for FR-023 and FR-024". The story uses "SDK-AUTH-FR-023". Correction: use the full IDs.

**M5. Phase Definition of Done copied into the wrong phases**
- File: `03-Implementation-Plan\Implementation-Phases.md`.
- Phase 5 DoD names US-046, which is a P8 story. Phase 8 DoD names US-027, which is a P5 story. The same paragraph is repeated in both.
- Phase 0 DoD says "All stories of the phase are merged", but the Phase 0 scope says "No code".
- Correction:
  - Write the shared DoD paragraph once in Definition-of-Done.md and link to it.
  - Keep only phase-specific exceptions: US-027 in Phase 5, US-046 in Phase 8.
  - Phase 0: say "completed and reviewed", not "merged".

**M6. Vague or unmeasurable completion criteria, expected outputs and exit criteria (repeated pattern)**
- **"Covered" is not a pass condition:** TASK-060 "VE-007 and VE-008 are covered" and TASK-074 "VE-016 is covered". Correction: "... pass".
- **Depends on a person's opinion:** TASK-004 completion "The architect can decide the comparison rule of DP-09". Correction: "The measurement table is attached to OQ-14 and OQ-15."
- **Double negatives:**
  - TASK-001: "No blocking question is without owner and date". Correction: "Every blocking question has an owner and a date."
  - TASK-072: "No broken event is lost without an error". Correction: "Every event without subject or time is reported as failed."
- **Unclear completion:** TASK-045 "No request continues as the user alone". Correction: "Every request with the acting-for header receives 403 `AUTH_DELEGATION_DENIED` after steps 1 to 8 pass."
- **Expected outputs that only describe quality:** "A working scheme for one issuer" (TASK-021), "Working delegated requests" (TASK-060), "Header check" (TASK-045), "Default resolver" (TASK-059). Correction: name the artifact and its observable result, for example "`IssuerSchemeConfigurator.cs` registered by `AddUdpAuth`; integration test green".
- **Unbounded values:**
  - TASK-073 step 2: "a limited number of tries". Name the count or the setting.
  - TASK-023 step 4: "a very long token". Give the length, for example "longer than the header limit".
  - TASK-075 testing: "at most 30 seconds plus the delivery time". Delivery time has no bound, and the baseline differs from US-028 AC 1 ("30 seconds after the shared write"). Use one baseline: "at most 30 seconds after the shared write".
- **Absolute claims that cannot be verified:**
  - Phase 4 exit: "External clients can never get a user token". CALIBRATE to "The mode-table test shows that an external client is refused a user token."
  - Phase 2 exit: "No mix of principals under load". State the load ("1,000 parallel requests", as in the testing strategy).
- **Result column lists nouns:** Milestones M7 "Logs, metrics, health and alerts" is a noun list, not a result. M3 "All callers without delegation are handled" is vague. Correction: state the check, for example "All decision-table rows except steps 3, 4 and 9 pass".

**M7. Workstream ownership contradicts itself**
- File: `Technical-Workstreams.md`.
- The `Errors` folder is assigned to workstream A, but US-016 ("Answer refusals from one place", Errors) is in workstream D.
- Line 3 names only US-030 and US-039 as running beside A in phase 2. It omits US-016.
- Correction: move US-016 to A, or move `Errors` to D, and update line 3.

---

#### Nit

**N1. Section text is a fragment or a rationale, not a description (repeated pattern)**
- Fragments with no verb or actor:
  - TASK-021: "One scheme built from an issuer setting."
  - TASK-060: "Step 9 of the decision table."
  - TASK-074: "Step 3 of the decision order."
  - TASK-058: "The stable part that does not depend on the remote contract."
  - TASK-115: "Early feedback on API and settings."
- Rationale instead of description:
  - TASK-004: "The revocation rule depends on ..."
  - TASK-061: "Service teams need it for their own tests."
- Correction: one sentence, "Build X that does Y."

**N2. "Testing Requirements" that are statements, not tests**
- TASK-002: "Each changed proposal is traced to the specifications that use it." Correction: "A second person checks that each changed proposal lists the specifications it changes."
- TASK-061: "Use it in the integration tests of this story." This is a step, not a test.
- TASK-072 and TASK-074 list cases but no expected results.

**N3. Unclear pronouns and actors in steps**
- TASK-115 step 2: "Call it with and without tokens". "It" could be the package or the service. Correction: "Call a protected endpoint of the pilot service ...".
- TASK-002 step 2: "Record approved, changed or rejected." Correction: "Record the decision ... for each proposal."
- TASK-072 step 4: "Apply the event to the own memory at once." Correction: "Apply the event to this instance's in-memory set immediately."
- US-023 AC 1: "when they send it in the header". Name the header and the establishment.
- US-023 AC 2: "it gets 503". Correction: "the caller receives 503".
- TASK-074 step 4: "if the setting is off". Name `Auth.Revocation.Enabled`.
- TASK-022 step 4: "Never copy exception text". Say into what: "into the reason, response or log".

**N4. Copied DoD line is vague**
- "Pages in `docs/` fit the behaviour" appears in Definition-of-Done.md and in every Story.md (47 or more files).
- Correction: "Pages in `docs/` describe the implemented behaviour and settings."

**N5. Acceptance criteria with a non-event trigger or an unspecified output**
- US-045 AC 3: "**when** they are read". Correction: "**then** the release notes list the missing features, the interim rules, the unsigned status and 'preview, not for production'".
- US-017 AC 4: "it stops and names the endpoint". Say where and what, as TASK-044 does: "the start-up error names the HTTP method and route".

**N6. Wrong verb for what the SDK does**
- Implementation-Plan reason 5 and US-045 Business Context say "user sign-in". Milestones M2 says "Services can authenticate users".
- The SDK validates tokens. It does not sign users in.
- Correction: "user token validation".

**N7. Undefined acronyms and vague wording for a fresh reader**
- Acronyms not defined: BFF (Risk-Register R-13), DGE (R-10), TAMM, AKS, SBOM (TASK-114).
- Unclear risk wording: R-07 "The choice between 403 and 401 step-up changes late". Correction: "The decision on whether step-up returns 401 or 403 is made after implementation."
- Vague phrases:
  - US-008: "sets them up strictly"
  - US-017: "are not enough"
  - US-045: "no invented defaults"
  - Phase 8 objective: "Prove the qualities"
  - Phase 7 approach: "Most calls exist already. This phase fills gaps."
- Correction: replace each with the concrete rule or the named quality attributes.

**N8. Backlog-Index points total can be confused with the task count**
- "31 stories are estimated with 119 points" sits next to "119 Tasks". The arithmetic is correct (119 points; 119 tasks; 175 work items in the import guide).
- Correction: write "119 story points" so the two numbers are not mixed up.

---

#### Checked, no finding
- Azure-DevOps-Import-Guide: steps are actions, the process mapping is clear, and the caveat about the untested import is calibrated (KEEP).
- Risk-Register preamble: the estimate caveat names an action, "Review them at each milestone" (KEEP).
- Implementation-Plan "no dates" caveat: it gives the reason (KEEP).
- Most task steps are imperative actions.
