# Conflicts and Ambiguities

Found by comparing SRS text, figures, tables and the SDK Template. The SRS was not changed.
"High" means that the outcome affects security, or blocks an acceptance test or a release.

| ID | Kind | Finding | Impact | Handling |
|---|---|---|---|---|
| CF-01 | Contradiction | FR-025 expects 403 for missing assurance on a privileged operation. FR-028, FR-021 and VE-015 expect 401 step-up for a User. | High | OQ-04, DP-08 |
| CF-02 | Gap | No rule separates Service, ExternalSystem and channel client tokens (FR-005, FR-012, 12.3). | High | OQ-05 |
| CF-03 | Gap | The asserted end-user has no transport, format or protection (FR-015). FR-026 also forbids identity headers. | High | OQ-09 |
| CF-04 | Gap | Revocation times are kept for less time than a token can be accepted (60 minutes against 60 plus skew). | High | OQ-15, DP-09 |
| CF-05 | Contradiction | Figure 5 step 7 shows forwarding for the platform audience. FR-032 makes on-behalf-of the default and forwarding an approved exception. | Medium | Resolved inside the SRS: the requirement text and change record 1.2 govern; the figure is out of date |
| CF-06 | Tension | Figure 6 step 6 and SS-IAM-FR-060 say issued tokens expire within their lifetime. FR-008 rejects them within 5 minutes. | Low | Resolved inside the SRS: FR-008 is the stronger, newer rule and the expiry still holds |
| CF-07 | Contradiction | SRS section 15 signs packages. The template ships unsigned packages (TPL-25). | High | OQ-22 |
| CF-08 | Gap | UAT refuses non-production issuers, but no production-class tenant is described for UAT. | High | OQ-19 |
| CF-09 | Tension | "No endpoint accepts a call without a token" (FR-005) against AKS health probes (FR-062). | Medium | OQ-08 |
| CF-10 | Gap | An External client in user context with no mode would default to on-behalf-of, which sends a user token outside UDP (FR-032, FR-034). | High | OQ-20, DP-13 |
| CF-11 | Inconsistency | SS-IAM-FR-016 puts the level in `acr`. The claims map reads `amr` for workforce tokens. | Medium | OQ-17 |
| CF-12 | Gap | TokenIdHash is required but no claim feeds it; DisplayName has none either (12.2, 12.3). | Medium | OQ-18 |
| CF-13 | Gap | Revocation events carry an unqualified subject identifier, while SubjectId is qualified by issuer. | High | OQ-14 |
| CF-14 | Circularity | The Auth SDK gives its credential to Messaging, Caching and Configuration, and also depends on them (FR-031, FR-008, FR-041, 14.2). | Medium | DP-16 |
| CF-15 | Gap | No settings for the outbound client ID and tenant (FR-030, FR-032, 14.2). | High | OQ-35 |
| CF-16 | Inconsistency | Figure 8 writes `MaxKeyCacheHours`; section 14.2 and NFR-003 write `Auth.Keys.MaxCacheHours`. | Low | Resolved inside the SRS: use the name in 14.2 |
| CF-17 | Gap | "Refreshed without restart where marked" (11.4), but no setting is marked (14.2). | Medium | OQ-24 |
| CF-18 | Inconsistency | SS-IAM-FR-062 says the IdentityDisabled event carries the subject identifier only. Section 11.2 adds reason category and timestamp. FR-008 needs the timestamp. | Medium | OQ-14 |
| CF-19 | Document defect | The table of contents lists pages up to 60; the document has 53 pages. | Low | For information to the SRS author. Page references here use the printed page number |
| CF-20 | Missing reference | ADR-IAM-05, 06 and 08 to 13, CONF-*, GAP-CMP-003 and CONFLICT-IAM-001 are cited but not included. Only ADR-IAM-01 to 04 appear in the decision record. | Medium | OQ-31 |
| CF-21 | Ambiguity | VE-014 says an untrusted assertion is "ignored" and also answered with 403. | Low | Read as: the request is refused with 403 and the asserted data is never exposed, as the FR-015 acceptance criterion says |
| CF-22 | Gap | Two sources for minimum assurance: code and settings. | Medium | OQ-26, DP-10 |
| CF-23 | Contradiction | FR-070 requires a test token issuer. SEC-001 forbids token issuing in the SDK, and SS-IAM-FR-010 forbids any other issuer in the platform. | Medium | OQ-36 |
| CF-24 | Inconsistency | Section 1.2 names a partner and workload pool. SS-IAM-FR-005 and FR-012 say external systems are clients, not a pool. Section 12.2 allows only Workforce and Customer. | Medium | OQ-05 |
| CF-25 | Gap | The governance tool writes role assignments directly to the tenant (SS-IAM-FR-021, Assumption 11). Nothing says how such a change becomes an event, so the 5-minute rule may not hold. | High | OQ-37 |
| CF-26 | Gap | A governance disable leaves the ADGov account active (SS-IAM-FR-056). FR-008 rejects old tokens, but nothing is said about new ones. | High | OQ-38 |
| CF-27 | Tension | Must items rely on Should items: FR-008, NFR-003 and VE-009 need health and alerts (FR-062, OBS-003 are Should); FR-015 is Must while SS-IAM-FR-041 is Should; SS-IAM-FR-063 relies on SS-IAM-FR-017. | Medium | The parts of FR-062 and OBS-003 that Must items need are planned as Must |
| CF-28 | Inconsistency | Figure 7 shows Pending, Locked and Deleted states and cites an undefined OP-2. SS-IAM-FR-065 knows only Enabled and Disabled. | Low | External; for information to the SRS author |
| CF-29 | Inconsistency | Figures 1 and 2 name an ADAFSA workforce directory and tenant. The text of v1.2 uses the ADGov tenant managed by DGE. | Low | Resolved inside the SRS: the text and DR-04 govern |
| CF-30 | Gap | Auth.Delegation.Enabled is true by default and then needs a resolver address, but the Delegation Service has no SRS yet. | Medium | OQ-12 |
| CF-31 | Gap | SRS 1.2 puts the SDK into BFFs, and FR-005 accepts no endpoint without a token. SS-IAM-FR-080 keeps tokens out of the browser, so browser calls to a BFF have none. | High | OQ-39 |

Only five items are treated as resolved, because the SRS itself decides them: CF-05, CF-06, CF-16, CF-21 and CF-29. All others are open or for information.
