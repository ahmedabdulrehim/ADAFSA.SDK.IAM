# Out-of-Scope Register

## 1. Out of scope by the SRS (chapter 5, pages 13 and 14)

| ID | Item | Handled by | Effect on this SDK |
|---|---|---|---|
| OOS-01 | Role and permission catalogue per service; admin roles per module | Defined per wave by each service team and registered through SS-IAM-FR-020 | The SDK ships no permission names or roles |
| OOS-02 | User interfaces, including Admin Portal User Management screens | Admin Portal SRS | None |
| OOS-03 | Storage and rules of delegation relationships | Empowerment & Delegation Service | The SDK only asks the resolver |
| OOS-04 | Customer and business profile data | Customer MDM | The principal carries identity fields only |
| OOS-05 | Business rules and data-level filtering | Each service, optionally with the Rule Decision Engine (DR-02) | The SDK offers the resource handler interface only |
| OOS-06 | Authorization on the message broker | Azure RBAC and the Messaging SDK. Messages never carry tokens | The SDK does not authorize broker access |
| OOS-07 | Transport identity and mTLS | Service mesh (CONF-002). A token is always required | The SDK ignores transport identity |
| OOS-08 | SAML at APIs | SAML stays inside IAM | The SDK accepts bearer access tokens only |
| OOS-09 | ADAFSA corporate identity outside UDP | DGE | None |
| OOS-10 | Non-.NET runtimes for the SDK | A non-.NET component needs an approved deviation | .NET 10 only |

## 2. Part A requirements implemented externally

These 42 requirements stay in force. Another team implements them, so they have no backlog items here.

| Requirement | Title | Priority | Responsible |
|---|---|---|---|
| SS-IAM-FR-001 | Workforce identity pool | Must | DGE; ADAFSA IAM |
| SS-IAM-FR-002 | Customer identity pool | Must | ADAFSA IAM |
| SS-IAM-FR-003 | UAE PASS federation | Must | ADAFSA IAM; UAE PASS |
| SS-IAM-FR-004 | Further identity providers | Should | ADAFSA IAM |
| SS-IAM-FR-009 | Legacy account proof and link | Should | IAM integration components; Customer MDM |
| SS-IAM-FR-011 | Supported flows | Must | ADAFSA IAM; channels |
| SS-IAM-FR-015 | Claims for the UDP principal | Must | ADAFSA IAM |
| SS-IAM-FR-017 | Claims enrichment | Should | IAM integration components |
| SS-IAM-FR-020 | Roles and scopes as code | Must | Service teams; ADAFSA IAM; DGE |
| SS-IAM-FR-022 | Roles in tokens, not groups | Must | ADAFSA IAM |
| SS-IAM-FR-023 | Default customer role | Should | ADAFSA IAM |
| SS-IAM-FR-024 | Organizational units | Must | DGE; IAM integration components |
| SS-IAM-FR-030 | Just-in-time privileged roles | Must | ADAFSA IAM; DGE |
| SS-IAM-FR-031 | Access reviews | Should | ADAFSA IAM; DGE |
| SS-IAM-FR-032 | Emergency access accounts | Must | ADAFSA IAM; DGE |
| SS-IAM-FR-050 | Identity profile | Must | IAM integration components |
| SS-IAM-FR-052 | User lookup and role administration | Must | IAM integration components |
| SS-IAM-FR-054 | Common API rules | Must | IAM integration components |
| SS-IAM-FR-055 | Organizational-unit queries | Should | IAM integration components |
| SS-IAM-FR-056 | Identity governance connector | Must | IAM integration components; DGE |
| SS-IAM-FR-061 | Customer self-service | Should | ADAFSA IAM; channels |
| SS-IAM-FR-062 | Identity lifecycle events | Must | IAM integration components |
| SS-IAM-FR-063 | Customer MDM link | Must | Customer MDM; IAM integration components |
| SS-IAM-FR-070 | Identity logs | Must | ADAFSA IAM; DGE |
| SS-IAM-FR-071 | Telemetry of integration components | Must | IAM integration components |
| SS-IAM-FR-072 | Identity alerts | Must | ADAFSA operations |
| SS-IAM-FR-080 | Web portals through the BFF | Must | BFF teams |
| SS-IAM-FR-081 | Mobile apps | Must | Mobile teams |
| SS-IAM-NFR-001 | Availability | Must | IAM integration components |
| SS-IAM-NFR-002 | Availability | Must | IAM integration components |
| SS-IAM-NFR-003 | Performance | Should | IAM integration components |
| SS-IAM-NFR-004 | Scalability | Must | ADAFSA IAM |
| SS-IAM-NFR-006 | Data residency | Must | ADAFSA; DGE; Microsoft |
| SS-IAM-NFR-007 | Localization | Must | ADAFSA IAM |
| SS-IAM-SEC-001 | Security | Must | ADAFSA IAM; DGE |
| SS-IAM-SEC-002 | Security | Must | ADAFSA IAM; DGE |
| SS-IAM-SEC-003 | Security | Must | Identity platform |
| SS-IAM-SEC-004 | Security | Must | ADAFSA IAM |
| SS-IAM-SEC-005 | Security | Must | ADAFSA IAM; DGE |
| SS-IAM-SEC-006 | Security | Must | ADAFSA IAM; service teams |
| SS-IAM-OBS-001 | Observability | Must | ADAFSA operations |
| SS-IAM-OBS-002 | Observability | Should | ADAFSA operations |

## 3. Not added, although related

- A Roslyn analyzer package. No requirement asks for one (DP-20).
- Support for SAML, opaque tokens or introspection.
- A user interface, command-line tool or administration API.
- Propagation of the acting-for context to other services, until OQ-13 is answered.
