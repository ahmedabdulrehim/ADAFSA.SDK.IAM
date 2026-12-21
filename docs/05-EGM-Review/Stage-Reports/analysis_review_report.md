# Review of the template and requirements analysis

Run before the specifications were finished. Two fresh reviewers.

The reviewer text below is unchanged. IDs, file names and counts are those at the time of the review.

## Reviewer: egm-zoom-out

### Zoom-out review: Architecture-Analysis, Requirements-Analysis, Assumptions-Register section 3

**Result:** 0 Blockers, 9 Majors, 4 Nits. Direction is sound, but DP-09, DP-13 and DP-15/DP-16 should not go to the architect as worded.

**Read in full:** the persona, the standard, the three targets, all 53 SRS pages in the extraction, and the template README, `sdk-package.yml` and `Validate-Pipelines.ps1`.

**Not read:** the Open-Questions-Register, SPEC-AUTH-007 and the other SDK repositories, which were not supplied. Some gaps below may already be partly covered by an OQ. I ran no reuse search against the other SDKs.

Points marked (K) rest on my knowledge of the Microsoft libraries, not on the supplied files. Confirm them before acting.

#### Proposals that contradict the SRS

| DP | Contradiction |
|---|---|
| DP-13 | Contradicts the second sentence of FR-034, and the Mode default in 14.2 (M1) |
| DP-08 | In the overlap case only, contradicts the requirement text of FR-028. The SRS conflicts with itself there (M4) |
| DP-09 | No direct contradiction with FR-008, but puts NFR-001 at risk and conflicts with the analysis's own statements (M2) |

I found no SRS contradiction in the other DPs. DP-11 replaces the "evict" of FR-041 with a marker. That still meets the acceptance criterion, provided a marker hit goes to the resolver and the marker outlives `CacheSeconds`.

#### Major

**M1. DP-13 forces a UDP workload token onto external calls**
- **Where:** Assumptions-Register.md, section 3, DP-13
- **Quote:** "A client marked External must set `Workload`."
- **Rationale:** FR-034 says "Calls to external systems shall use the credentials registered for that integration." Those can be a certificate or an approved secret in Key Vault (1.2, 11.4), not the UDP workload identity. DP-13 makes the workload token the only legal choice. It also fails start-up when no mode is set, although 14.2 gives a default ("OnBehalfOf in user context, Workload otherwise"). Rejecting Forward and OnBehalfOf for External is right.
- **Correction:** Keep those two rejections. For External clients, attach no UDP token by default and leave the integration credential to the integration adapter. Allow `Workload` only where that identity is the registered credential. State the departure from the 14.2 default and raise it as a question.

**M2. DP-09 puts a network call on the request path and has no failure rule**
- **Where:** Assumptions-Register.md, DP-09; Architecture-Analysis.md, section 6, risk 2; Requirements-Analysis.md, NFR-001 row and section 6
- **Quotes:** "Each instance keeps a local copy for at most 30 seconds per subject"; "Other requests depend on no remote service once keys are cached"; "2 ms at the 95th percentile rules out any network call per request"
- **Rationale:**
  - Every subject not seen by that instance in the last 30 seconds needs a shared-cache read. On a public portal with many users this can be a large share of requests, so it can break the 2 ms target. It also makes risk 2 untrue.
  - Nothing says what happens when the shared cache is down or has lost entries. Accepting the token silently disables revocation. FR-052 does not list this case for 503.
  - With one competing consumer, only the instance that receives an event sees the lag. FR-008 requires health to be degraded on lag, and the proposal does not say how the other instances learn of it.
- **Correction:** Keep the single consumer. Let each instance refresh the whole set of recent revocations in the background, for example every 30 seconds. The set covers only about the last 65 minutes, and the request path then reads memory only. This needs the Caching SDK to support reading the set, so add that to the related question. Add an explicit rule for a stale or unavailable store, and a shared lag indicator. Correct risk 2.

**M3. DP-15 and DP-16 do not work together as worded**
- **Where:** Assumptions-Register.md, DP-15 and DP-16
- **Quotes:** "Use the authority of the issuer that validated the inbound token"; "Build the workload credential only from the AKS Workload Identity environment"
- **Rationale:** The AKS environment supplies one client ID and one tenant (K). On-behalf-of must be done by the application that is the audience of the inbound token, in the issuing tenant. With a workforce and a customer tenant, that means two registrations. If the AKS identity is a managed identity, it cannot perform the exchange at all (K). On-behalf-of is the default user-context mode (FR-032), so this affects the main path. Section 6 of the Requirements-Analysis names the missing settings, but the DPs read as if the matter were solved.
- **Correction:** Split the two concerns. DP-16 covers only the federated assertion and the service's own identity. DP-15 uses that assertion with a client ID per issuer. Mark DP-15 as blocked until the source of that client ID is decided (OQ-35).

**M4. DP-08 overstates compliance and leaves administrators with no step-up**
- **Where:** Assumptions-Register.md, DP-08
- **Quote:** "Satisfies both acceptance criteria as written … If both apply to one permission, 403 wins."
- **Rationale:** FR-028 requires 401 whenever a User is below the minimum of the requested permission. For a privileged permission that also has a configured minimum, DP-08 returns 403, which breaks that text. Chapter 13 says a 403 caller "must not retry with the same token". An administrator who only needs stronger sign-in therefore gets no signal to step up.
- **Correction:** State that the overlap case departs from FR-028. Put the alternative to the decision owner: 403 when the admin role is missing, 401 step-up when only assurance is missing. That needs a change to the FR-025 acceptance criterion. Keeping the choice in one mapping function is good.

**M5. DP-03 contains no proposal, and the request flow shows an order that cannot hold**
- **Where:** Assumptions-Register.md, DP-03; Architecture-Analysis.md, section 3
- **Quotes:** "Evaluate every request in the order defined in SPEC-AUTH-007"; diagram: "Evaluate permission and assurance", then the resolver call
- **Rationale:** The architect is asked to approve an order that the register does not state. The diagram finishes permission evaluation before delegation is resolved. FR-021 makes "required delegation context" one of the permission requirements, so that evaluation needs the resolver result first.
- **Correction:** List the order and the winning outcome in DP-03, one line per step. In the diagram, split evaluation into token-based requirements, then delegation, then the delegation requirement and the final decision.

**M6. Principal type has no rule, yet it is marked "Implemented" and has no proposal**
- **Where:** Requirements-Analysis.md, section 1 (points 2 and 5) and the FR-012 row; Assumptions-Register.md, section 3
- **Quotes:** "The rule that separates Service from ExternalSystem is missing in the SRS"; "The security core can start now"
- **Rationale:** FR-015 is "Requires clarification" for the same kind of gap. Section 6 says authorization depends on FR-012. The register claims to cover points where "the design needs an answer", but offers nothing here. Teams could build the core on a guess.
- **Correction:** Use the same disposition as FR-015, or add a DP with a safe interim rule. For example, an app-only client not positively identified as a UDP workload is `ExternalSystem`, never `Service`. Qualify point 2 accordingly and update the counts if the disposition changes.

**M7. Package boundaries hide two dependency problems**
- **Where:** Architecture-Analysis.md, section 4 and section 6, risk 1; Assumptions-Register.md, DP-02 and DP-16
- **Quotes:** "Must not hold: ASP.NET Core request pipeline types"; diagram: core → "Microsoft.Identity.Web, Microsoft.IdentityModel, MSAL"; "Keep Messaging, Caching and Audit Trail behind small adapters"
- **Rationale:**
  - Microsoft.Identity.Web brings in the ASP.NET Core shared framework (K). Placing it under the core defeats the split for workers.
  - The diagram omits Messaging and Caching, although FR-008 and FR-041 need them. FR-031 has those SDKs take their credential from the Auth SDK. If each references the other, the packages form a cycle. DP-16 solves only the start-up order.
  - The Audit Trail adapter is not needed. In 11.3, `IActorContextProvider` is an output that the Audit Trail SDK reads.
- **Correction:** Put Microsoft.Identity.Web in the ASP.NET Core package, and MSAL and IdentityModel in the core. Show where the Messaging and Caching adapters live. Hand the credential over as the standard Azure `TokenCredential` type, so other SDKs need no reference to this one. Drop the Audit Trail adapter from DP-02.

**M8. Portability is analysed for inbound tokens only**
- **Where:** Requirements-Analysis.md, NFR-007 row; Assumptions-Register.md, DP-17
- **Quotes:** "All provider names live in the mapping profile"; "The second uses non-Entra claim names"
- **Rationale:** NFR-007 requires a product replacement to need "only configuration changes". Outbound tokens (FR-030, FR-032) also depend on the provider: authority, federated assertion and on-behalf-of support. Neither the analysis nor DP-17 mentions them, so the conformance suite could pass while outbound calls still fail after a replacement.
- **Correction:** Add outbound acquisition to the NFR-007 implication. Either cover client credentials and on-behalf-of against the second issuer, or record the limit and ask whether NFR-007 includes outbound.

**M9. DP-18 leaves background work in user context undefined**
- **Where:** Assumptions-Register.md, DP-18; Architecture-Analysis.md, section 5, Principal row
- **Quotes:** "dropped when the request ends"; Principal: "Request and the work it starts"
- **Rationale:** After the request ends, background work still has a User principal but no token to exchange. The 14.2 default is "OnBehalfOf in user context, Workload otherwise". An implementer could fall back to the workload token and silently change the caller's identity, possibly to one with more rights.
- **Correction:** Keep DP-18 and add: if a User principal is present but the user token is gone, acquisition fails with the typed exception of VE-011. It never falls back to `Workload`. A service that wants its own identity must set it explicitly.

#### Nit

**N1. WA-01 is justified, but its reason is incomplete**
- **Where:** Assumptions-Register.md, section 2, WA-01
- **Quote:** "The SRS separates 'the service' and 'the SDK' (1.1)"
- **Rationale:** The decision is sound. The SRS has separate Parts, chapter 15 deploys the integration components "like other UDP services on AKS", and the template only packs and publishes NuGet packages. However, 1.1 also says the SRS is the baseline "for building and testing both". Forty-three requirements are therefore left without a delivery baseline here.
- **Correction:** Quote that sentence in WA-01, name who must confirm the scope, and repeat the consequence in section 1 of the Requirements-Analysis.

**N2. DP-07 closes only half of the guard**
- **Where:** Assumptions-Register.md, DP-07
- **Quote:** "A spelling mistake must not switch a guard off."
- **Rationale:** The same applies to the issuer's environment class. FR-007 blocks issuers "marked non-production", so an unmarked issuer would pass in PROD.
- **Correction:** Treat a missing or unknown issuer class as a start-up error.

**N3. The impact of OQ-05 is undercounted**
- **Where:** Requirements-Analysis.md, section 1, point 5
- **Quote:** "Three requirements need that rule."
- **Rationale:** The tables cite OQ-05 on four rows: FR-004, FR-005, FR-012 and FR-021. FR-043 also needs it, because Service maps to System and ExternalSystem to Integration, but that row does not cite it.
- **Correction:** Align the count and add OQ-05 to FR-043.

**N4. The state table misses the revoked-grant marker**
- **Where:** Architecture-Analysis.md, section 5
- **Quote:** "Positive delegation grants | Caching SDK"
- **Rationale:** DP-11 adds a second shared-cache item, whose lifetime matters for security.
- **Correction:** Add a row for the marker, with a lifetime of at least `Auth.Delegation.CacheSeconds` plus a margin for a check already running.

#### Proposals with no finding

DP-01, 04, 05, 06, 10, 11 (apart from N4), 12, 14, 19 and 20 are proportionate. DP-19 matches the exact-version check in `sdk-package.yml`. Apart from the Audit Trail adapter in DP-02, I found no unneeded proposal.

## Reviewer: egm-codebase-details

### Review result: template analysis and requirements analysis, against the SRS and SDK template

**Verdict: needs changes. 0 Blocker, 11 Major, 10 Nit.**
- The register is complete. All 124 requirement IDs are present once, with no invented IDs and no wrong priority, page or meaning.
- The main problems are SRS contradictions nobody recorded, template rules that conflict with the template's own validator, and wrong labels or dispositions.

Paths are under `D:\1-Udp\IAM Sdk Specs V2\`. "V" is `Validate-Pipelines.ps1`, "P" is `sdk-package.yml`.

#### Major

##### SRS gaps and contradictions missing from `01-Requirements-Analysis\Conflicts-and-Ambiguities.md` and `Open-Questions-Register.md`

**M1. Test issuer against the single-issuer and no-issuing rules**
- SDK-AUTH-SEC-001 (p44-45): the SDK "shall not implement its own cryptography, token parsing or token issuing".
- SS-IAM-FR-010 (p20): "No other token issuer is allowed in the platform". Its AC says the issuer list "contains only the IAM tenants of its environment".
- SDK-AUTH-FR-070 (p44) requires "a test token issuer", and `Auth.TestIssuer` is allowed in DEV and TEST (p51).
- Correction: add a CF and an OQ. Suggested interim rule: the test issuer lives only in the test-kit package, uses Microsoft libraries, and is a stated exception for DEV and TEST.

**M2. Identity pool of workloads and external systems**
- Section 1.2 (p5) lists three pools, including a "Partner and workload pool". Scope item 1 (p13) agrees.
- SS-IAM-FR-005 (p19) and SDK-AUTH-FR-012 (p35) say external systems are "clients, not an identity pool".
- Section 12.2 (p48) allows only Workforce or Customer, "from the issuer setting".
- It is therefore undefined which tenant issues workload and external tokens, and what IdentityPool they get. OQ-05 asks only about classification, and OQ-35 only about outbound registration.
- Correction: add a CF, and extend OQ-05 or add an OQ.

**M3. Role changes that bypass the event publisher**
- SS-IAM-FR-021 (p23) and Assumption 11 (p53) say the governance tool writes assignments to the workforce tenant directly.
- SS-IAM-FR-056 (p26) says the same tool adds and removes entitlements through the Integration API connector.
- No text says how a direct write, a group move, a PIM activation or a DGE change becomes a `RoleAssignmentChanged` event.
- Without that event, the 5-minute rule (SDK-AUTH-FR-008, SS-IAM-FR-021 AC) cannot be met. OQ-14 and OQ-16 cover event content and distribution, not detection.
- Correction: add a High CF and an OQ that blocks end-to-end acceptance of FR-008.

**M4. A governance "disable" has no lasting enforcement point**
- SS-IAM-FR-056 (p26): disable acts "on UDP access only". The ADGov account stays active.
- SDK-AUTH-FR-008 rejects only tokens issued before the event. The SRS does not say what stops the user getting a new token with a later `iat`.
- Correction: add a High OQ for the IAM team: does disable also block token issue or remove the app assignment?

**M5. Must requirements that depend on Should requirements**
- FR-008 (Must, p35), NFR-003 (Must) and VE-009 need degraded health or fail-closed health reporting, but SDK-AUTH-FR-062 is Should.
- FR-008 and VE-009/010 need alerts, but SDK-AUTH-OBS-003 is Should.
- SS-IAM-FR-063 (Must, p28) sends Emirates ID and date of birth at sign-in. The mechanism described is SS-IAM-FR-017 (Should, p22).
- SDK-AUTH-FR-015 is Must, while the TAMM capability SS-IAM-FR-041 is Should.
- Correction: add one CF. Treat the health and alert parts needed by the Must items as Must for planning.

##### Traceability matrix

**M6. Dispositions are undefined and inconsistent**
- Only SDK-AUTH-FR-015 is "Requires clarification".
- The Open Questions Register also marks FR-005 (part), FR-008, FR-012, FR-030, FR-032, FR-040, FR-041, FR-044 and FR-045 as blocked. It marks acceptance of FR-007, FR-025 and FR-035 as blocked too.
- The matrix shows these as "Implemented" or "Partially implemented by this SDK". VE-014 is also "Implemented", although FR-015 is not.
- Correction: define the values, then add a separate "Blocked by" status, or apply "Requires clarification" consistently.

**M7. Open-question links are incomplete**
- OQ-17 covers the workforce assurance source, but lists only FR-017 as affected. It also affects FR-010, FR-021, FR-025 and FR-028.
- Every Part A row shows "-" for open questions, although the OQs cite Part A items:
  - OQ-17: SS-IAM-FR-016 and SS-IAM-FR-024
  - OQ-19: SS-IAM-FR-002 and SS-IAM-FR-008
- By subject, OQ-14 also affects SS-IAM-FR-062, and OQ-09 affects SS-IAM-FR-041.
- Correction: update both files.

##### Template analysis (`00-Template-Analysis\`)

**M8. The validator contradicts the template's versioning and release rules, and this is not recorded**
- V322 requires `versionMajorMinor` to equal `0.1` for every checked SDK. README section 6 (lines 181-182) requires Minor and Major increases. Any increase fails the `-SdkRoot` check.
- V311 requires `refs/heads/main`. README lines 67 and 261-262 require a protected tag for release. Moving to the tag also fails.
- TCN-14 says only that `1.0` "needs a deliberate base change". TCN-07 mentions only the SDK list and package counts.
- Correction: add this to `Template-Constraints.md` (TCN-07, TCN-14) and to the proposed template changes. Checklist item 15 cannot pass after the first version increase or the move to a tag.

**M9. TPL-09 overstates what is enforced**
- TPL-09 (Explicit): "lock files are committed. NuGet audit is enforced", citing P86-91.
- P87 runs only `dotnet restore --locked-mode`. "NuGetAudit enforced" appears only in the step's display name (P89). Failing on audit findings depends on SDK repository settings the template does not contain.
- Committed lock files are inferred from locked mode. README line 87 even says "lock files if enabled".
- This matters for SDK-AUTH-SEC-005, "critical findings shall block release". The Scan stage runs only `code,artifacts` (P289).
- Correction: keep locked restore as Explicit and move the other two to Inferred. Add a constraint that the SDK repository must make audit findings fail the build, and link it to SEC-005.

**M10. Mandatory instructions are labelled as recommendations**
- TPL-R5: README line 226 says "Complete a validation-only main run and a policy-triggered PR run for every SDK."
- TPL-R6: README lines 205-207 say "Before approving production use, provision and run the SDK-specific integration infrastructure".
- Also missing as a rule: README line 122, "Approvers must inspect tests, skip warnings, scan results, packages and SBOM."
- Correction: move R5 and R6 to Explicit and add the approver rule.

**M11. The template's Git state is missing**
- `Template-Inventory.md`: "It is not a Git repository. It holds five files."
- That may be true of `D:\1-Udp` itself, but `ADAFSA.Sdk.Templates` is a Git clone. It has an origin remote and a `main` branch, and the clone log shows commit `745dc08cf60237e0cefaaf4b644f95dcf806bcb4`.
- README lines 4-5 ("not yet a Git repository") are therefore out of date, which is also not noted.
- Correction: state that the template is a clone, record the commit analysed, and note the stale README text.

#### Nits

- **N1. Register, verbatim claim.** The header says texts are copied "without change", but line-break hyphens left stray spaces:
  - "read- only" in the SS-IAM-FR-055 requirement text
  - "FR- 020" (SS-IAM-FR-008), "FR- 056" (SS-IAM-FR-021), "SDK-AUTH-FR- 023" (SS-IAM-FR-082)
  - "SS- IAM-FR-055" (SDK-AUTH-FR-017), "SDK-AUTH-FR- 028" (SDK-AUTH-FR-021), "SDK-AUTH-VE- 008" (SDK-AUTH-FR-035)
- **N2. Register, DR-04 and DR-05 are shortened without saying so.**
  - DR-04 drops "UDP administrative unit, PIM and application roles applied by DGE".
  - DR-05 drops "proven in staging before UAT", the rule that other routes need SS-IAM-FR-007, and the Profile ID link by Customer MDM (p6).
  - Copy them in full or mark them as summaries.
- **N3. CF-06 cites only Figure 6.** The same statement is requirement text in SS-IAM-FR-060 (p27): "Issued access tokens expire within their lifetime (FR-013)". The resolution still holds.
- **N4. Figure 7 conflict not recorded.** It shows Pending verification, Locked and Deleted states. SS-IAM-FR-065 (p28) says identity state is "Enabled or Disabled". The figure also cites "OP-2", which is undefined.
- **N5. Stale names in figures not recorded.** Figure 2 says "ADAFSA workforce tenant" and Figure 1 says "ADAFSA workforce directory / HR source". The v1.2 text uses the ADGov tenant managed by DGE.
- **N6. Missing settings not recorded.** FR-002 needs scheduled, rate-limited key refresh, but 14.2 has no setting for the interval or limit. `Auth.Logging.SuccessEvents` is "Off in PROD", with no value for other environments and no requirement behind it.
- **N7. Delegation defaults can stop start-up.** `Auth.Delegation.Enabled` defaults to true and `ResolverAddress` is then required (p51). The Delegation Service has no SRS yet (Figure 1). Ask whether services without delegation must turn it off.
- **N8. Matrix, SS-IAM-FR-060.** It is "Implemented externally", while SS-IAM-FR-021 and 065 are "Partially implemented" because of SDK-AUTH-FR-008. Figure 6 step 3 raises the same events for leavers. Use the same disposition and link UC-008 to SPEC-AUTH-011.
- **N9. Template analysis wording.**
  - `packageMetadata` (P15-17, P133, P191; README line 171) is never mentioned. It is one shared object applied to every package, so it cannot carry different descriptions for a three-package family.
  - `Template-Architecture-Analysis.md` section 5 says no extension is known for publishing. TCN-11 and CF-07 say signing is needed.
- **N10. Label precision.**
  - "`*PublicApi.approved.txt` exists for every packable library" (checklist item 8; architecture analysis section 6) is inferred. The template only compares snapshot files that exist.
  - TPL-R2 "Consider package source mapping" should read "review it if enabled" (README line 87).

#### Checks completed

- **IDs:** 124 headings in the register and 124 rows in the matrix (46 FR, 7 NFR, 6 SEC and 2 OBS in Part A; 46 FR, 9 NFR, 5 SEC and 3 OBS in Part B). The 24 VE, 28 UC, 6 DR and 4 DEV items are all present.
- **Texts, priorities, pages and references:** read side by side with the SRS text. This was by eye, not a scripted comparison, so a one-character difference could remain.
- **Scrambled tables:** pages 15, 16, 30, 31, 44, 45, 48, 49 and 51 checked against the page images in the scratchpad. Figures 1 to 9 also viewed.
- **CF-01 to CF-22 and OQ-01 to OQ-35:** each checked against the SRS. Apart from the points above, they are true. `CONFLICT-IAM-001` does exist, in Figure 9.
- **Template citations:** all cited P and V lines and README sections checked. The line numbers are correct; only the interpretations above need changes.

#### Checks not completed

- The PDF could not be rendered here (`pdftoppm` is missing). I relied on the existing page images, and pages without an image were checked from extracted text only. The DR status column on page 6 is scrambled there; the register's reading fits the change record on page 2.
- File sizes in `Template-Inventory.md` were not checked.
- `Validate-Pipelines.ps1` was not run. M8 comes from reading its assertions.
- The SPEC-AUTH documents were not available, so the matrix's specification column was checked only for plausibility. DP entries were read only where a target cites them.
