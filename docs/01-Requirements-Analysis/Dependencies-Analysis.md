# Dependencies Analysis

## 1. Dependencies listed in the SRS (chapter 16)

| ID | Dependency | Provided by | Needed by |
|---|---|---|---|
| DEP-01 | Production and non-production External ID tenants, UAE PASS onboarding | ADAFSA with DGE | Integration test of customer tokens |
| DEP-02 | ADGov directory: groups, units, `orgUnit` extension, registrations | DGE | Integration test of workforce tokens |
| DEP-03 | Delegation service SRS: resolver contract, DelegationRevoked | Delegation Service team | SPEC-AUTH-008 |
| DEP-04 | Customer MDM link interface | Customer MDM team | None |
| DEP-05 | Messaging SDK and the Event Hubs Schema Registry | Messaging SDK team | SPEC-AUTH-008, 009, 011 |
| DEP-06 | Azure Configuration Service, including the UAE Central replica | Platform team | SPEC-AUTH-002 |
| DEP-07 | AKS Workload Identity on all clusters, federated with the tenants | Platform team | SPEC-AUTH-012 |
| DEP-08 | Logging, APM, Caching and Audit Trail SDKs | SDK owners | SPEC-AUTH-008, 009, 011, 014 |
| DEP-09 | Written data-location confirmation from Microsoft and DGE | ADAFSA | Production go-live of IAM; not an SDK task |
| DEP-10 | Agreement on the identity governance connector | ADAFSA, DGE, Reach | None |
| DEP-11 | Authority source for company representation | Customer MDM; ADAFSA | Data behind SPEC-AUTH-008 |
| DEP-12 | Approval of the alternative sign-in route | ADAFSA Information Security | None |
| DEP-13 | ADAFSA-TAMM trust agreement | ADAFSA; TAMM | SPEC-AUTH-010 |
| DEP-14 | Legacy sources in scope for linking | Programme | None |

Numbers match the SRS: DEP-01 is SRS dependency 1.

## 2. Dependencies found in the analysis

| ID | Dependency | Provided by | Needed by |
|---|---|---|---|
| DEP-15 | Common SRS v1.0: error envelope, correlation ID, deprecation rules | Solution architect | SPEC-AUTH-005, 001 (OQ-03) |
| DEP-16 | Change to `Validate-Pipelines.ps1`: include the IAM SDK, allow version increases and a release tag | Template owners | SPEC-AUTH-001 (TCN-07, TCN-15) |
| DEP-17 | Repository, pipeline definition, feed and environment authorization | Platform team | SPEC-AUTH-001 |
| DEP-18 | Package signing flow | ADAFSA; template owners | Production release (OQ-22) |
| DEP-19 | App registrations for test and for on-behalf-of, per tenant | IAM team; DGE | SPEC-AUTH-012 (OQ-35) |
| DEP-20 | An existing UDP SDK repository as a model for conventions | Platform team | SPEC-AUTH-001 (OQ-33) |

## 3. Library dependencies

| Library | Used for | Basis |
|---|---|---|
| Microsoft.Identity.Web | Validation and token acquisition | DR-01 |
| Microsoft.IdentityModel | Token handling and metadata | SDK-AUTH-SEC-001 |
| MSAL | Outbound tokens and cache | SDK-AUTH-SEC-001 |
| Microsoft Graph | **Forbidden** | SDK-AUTH-FR-036 |
| Rule Decision Engine client | **Forbidden** | SDK-AUTH-FR-027 |

Versions are chosen at implementation time and fixed in lock files (TPL-09).

## 4. Dependencies between SDK requirements

| Requirement | Depends on |
|---|---|
| SDK-AUTH-FR-001 | SDK-AUTH-FR-003 |
| SDK-AUTH-FR-002 | SDK-AUTH-FR-003, SDK-AUTH-FR-035 |
| SDK-AUTH-FR-004 | SDK-AUTH-FR-001 |
| SDK-AUTH-FR-005 | SDK-AUTH-FR-001, SDK-AUTH-FR-012, SDK-AUTH-FR-050 |
| SDK-AUTH-FR-007 | SDK-AUTH-FR-003 |
| SDK-AUTH-FR-008 | SDK-AUTH-FR-001, SDK-AUTH-FR-013, SDK-AUTH-FR-046, SDK-AUTH-FR-050 |
| SDK-AUTH-FR-010 | SDK-AUTH-FR-001, SDK-AUTH-FR-003 |
| SDK-AUTH-FR-011 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-012 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-013 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-014 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-015 | SDK-AUTH-FR-010, SDK-AUTH-FR-012, SDK-AUTH-FR-051 |
| SDK-AUTH-FR-016 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-017 | SDK-AUTH-FR-010 |
| SDK-AUTH-FR-020 | SDK-AUTH-FR-010, SDK-AUTH-FR-051 |
| SDK-AUTH-FR-021 | SDK-AUTH-FR-010, SDK-AUTH-FR-012, SDK-AUTH-FR-020, SDK-AUTH-FR-028, SDK-AUTH-FR-040 |
| SDK-AUTH-FR-022 | SDK-AUTH-FR-020 |
| SDK-AUTH-FR-023 | SDK-AUTH-FR-005, SDK-AUTH-FR-020 |
| SDK-AUTH-FR-024 | SDK-AUTH-FR-005 |
| SDK-AUTH-FR-025 | SDK-AUTH-FR-021, SDK-AUTH-FR-028 |
| SDK-AUTH-FR-026 | SDK-AUTH-FR-010, SDK-AUTH-FR-040 |
| SDK-AUTH-FR-027 | SDK-AUTH-FR-020 |
| SDK-AUTH-FR-028 | SDK-AUTH-FR-021, SDK-AUTH-FR-050 |
| SDK-AUTH-FR-030 | SDK-AUTH-FR-035, SDK-AUTH-FR-046 |
| SDK-AUTH-FR-031 | SDK-AUTH-FR-030 |
| SDK-AUTH-FR-032 | SDK-AUTH-FR-011, SDK-AUTH-FR-030 |
| SDK-AUTH-FR-033 | SDK-AUTH-FR-032 |
| SDK-AUTH-FR-034 | SDK-AUTH-FR-032 |
| SDK-AUTH-FR-040 | SDK-AUTH-FR-001, SDK-AUTH-FR-010, SDK-AUTH-FR-035 |
| SDK-AUTH-FR-041 | SDK-AUTH-FR-040, SDK-AUTH-FR-046 |
| SDK-AUTH-FR-042 | SDK-AUTH-FR-010, SDK-AUTH-FR-040 |
| SDK-AUTH-FR-043 | SDK-AUTH-FR-042 |
| SDK-AUTH-FR-044 | SDK-AUTH-FR-020, SDK-AUTH-FR-040 |
| SDK-AUTH-FR-045 | SDK-AUTH-FR-043 |
| SDK-AUTH-FR-046 | SDK-AUTH-FR-002, SDK-AUTH-FR-030, SDK-AUTH-FR-041 |
| SDK-AUTH-FR-052 | SDK-AUTH-FR-002, SDK-AUTH-FR-035 |
| SDK-AUTH-FR-060 | SDK-AUTH-FR-050, SDK-AUTH-FR-051 |
| SDK-AUTH-FR-062 | SDK-AUTH-FR-002, SDK-AUTH-FR-008 |
| SDK-AUTH-FR-070 | SDK-AUTH-FR-010 |
| SDK-AUTH-NFR-001 | SDK-AUTH-FR-001, SDK-AUTH-FR-010 |
| SDK-AUTH-NFR-002 | SDK-AUTH-FR-030, SDK-AUTH-FR-032 |
| SDK-AUTH-NFR-003 | SDK-AUTH-FR-002, SDK-AUTH-FR-052 |
| SDK-AUTH-NFR-007 | SDK-AUTH-FR-003, SDK-AUTH-FR-010 |
| SDK-AUTH-NFR-008 | SDK-AUTH-FR-006 |
| SDK-AUTH-NFR-009 | SDK-AUTH-FR-006 |
| SDK-AUTH-SEC-002 | SDK-AUTH-FR-060, SDK-AUTH-FR-061 |
| SDK-AUTH-SEC-003 | SDK-AUTH-FR-070 |
| SDK-AUTH-SEC-004 | SDK-AUTH-FR-002 |
| SDK-AUTH-OBS-001 | SDK-AUTH-FR-061 |
| SDK-AUTH-OBS-002 | SDK-AUTH-FR-050, SDK-AUTH-FR-051, SDK-AUTH-FR-052 |
| SDK-AUTH-OBS-003 | SDK-AUTH-FR-061 |

## 5. What can start without other teams

| Can start now | Needs a decision first | Needs another team's contract |
|---|---|---|
| 001, 002, 003, 004, 013, 015 | 005 (envelope), 006 and 007 (parts), 010, 012 (tenant settings) | 008, 009, 011; adapters of 014 |

Numbers are specification numbers.
