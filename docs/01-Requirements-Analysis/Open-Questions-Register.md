# Open Questions Register

40 questions. The "interim rule" lets work continue. It is not a decision and must be confirmed.

## Overview

| ID | Title | Level | Owner | Affected requirements |
|---|---|---|---|---|
| OQ-01 | Repository, package and type names | Before first publish | ADAFSA platform team | FR-006 |
| OQ-02 | Contracts of the other UDP SDKs | Blocks adapter work | Owners of the Logging, APM, Caching, Messaging, Configuration and Audit Trail SDKs | FR-006, FR-008, FR-031, FR-041, FR-043, FR-045, FR-060, FR-061, OBS-001 |
| OQ-03 | Common SRS content | Blocks the error contract | Solution architect | FR-001, FR-033, FR-050, FR-051, FR-052, NFR-006, OBS-002 |
| OQ-04 | Privileged access below minimum assurance: 403 or 401 | Blocks FR-025 acceptance | Solution architect; security | FR-025, FR-028 |
| OQ-05 | Telling Service, ExternalSystem and channel client tokens apart | Blocks FR-012 and FR-005 | Solution architect; IAM team | FR-004, FR-005, FR-012, FR-021, FR-043, SS-IAM-FR-005 |
| OQ-06 | Public projection of PublicRead | Blocks part of FR-005 | Solution architect | FR-005 |
| OQ-07 | User tokens on PublicRead, and application tokens on unmarked endpoints | Before FR-005 acceptance | Solution architect | FR-005 |
| OQ-08 | Endpoints that cannot carry a token | Before first deployment | Solution architect; platform team | FR-005 |
| OQ-09 | Transport and protection of the asserted end-user | Blocks FR-015 | ADAFSA; TAMM; solution architect | FR-015, FR-026, SS-IAM-FR-041 |
| OQ-10 | Format of the acting-for header | Blocks FR-040 | Solution architect; Delegation Service team | FR-040 |
| OQ-11 | Delegation resolver contract | Blocks FR-040, FR-041 and FR-044 | Delegation Service team | FR-040, FR-041, FR-044 |
| OQ-12 | Acting-for context that cannot be checked | Before FR-040 acceptance | Solution architect | FR-040, FR-044 |
| OQ-13 | Acting-for context on downstream calls | Before FR-032 acceptance | Solution architect | FR-032 |
| OQ-14 | Identity fields and time in revocation events | Blocks FR-008 | IAM integration team | FR-008, FR-013, SS-IAM-FR-062 |
| OQ-15 | How long revocation times are kept | Blocks FR-008 acceptance | Solution architect; security | FR-008 |
| OQ-16 | Revocation event distribution, lag and cache loss | Blocks FR-008 | Messaging SDK team; solution architect | FR-008 |
| OQ-17 | Source of the workforce assurance level and orgUnit | Before integration test | IAM team; DGE | FR-010, FR-017, FR-021, FR-025, FR-028, SS-IAM-FR-016, SS-IAM-FR-024 |
| OQ-18 | Claims missing from the claims map | Before principal freeze | IAM team; solution architect | FR-010 |
| OQ-19 | Current environment and the tenant used by UAT | Blocks FR-007 acceptance | Platform team; IAM team | FR-003, FR-007, SEC-003, SS-IAM-FR-002, SS-IAM-FR-008 |
| OQ-20 | Calls to external systems | Before FR-034 acceptance | Solution architect; integration teams | FR-032, FR-034 |
| OQ-21 | On-behalf-of calls from background work | Before FR-032 acceptance | Solution architect | FR-032 |
| OQ-22 | Package signing | Blocks production release | ADAFSA; template owners | NFR-006 |
| OQ-23 | Health with several issuers | Before FR-062 acceptance | Solution architect; operations | FR-062 |
| OQ-24 | Settings refreshed without restart | Before configuration freeze | Solution architect | All |
| OQ-25 | Resilience values | Blocks FR-035 acceptance | Platform team | FR-035 |
| OQ-26 | Minimum assurance in code and in settings | Before FR-021 acceptance | Solution architect | FR-021, FR-028 |
| OQ-27 | Assurance of application callers and asserted users | Before FR-021 acceptance | Solution architect | FR-015, FR-021, FR-028 |
| OQ-28 | Audit actor for asserted users; CustomerContext for staff | Before FR-043 acceptance | Audit Trail SDK team; solution architect | FR-015, FR-042, FR-043 |
| OQ-29 | Identity fields of the message envelope | Blocks FR-045 | Messaging SDK team; Audit Trail SDK team | FR-045 |
| OQ-30 | Unknown key while metadata is unreachable | Before FR-052 acceptance | Solution architect | FR-002, FR-052 |
| OQ-31 | Documents and decisions referred to but not supplied | Before design approval | Solution architect | All |
| OQ-32 | Second issuer and performance baseline | Blocks NFR-001 acceptance | QA; solution architect | NFR-001, NFR-007 |
| OQ-33 | Engineering conventions the template does not define | Before first code review | ADAFSA platform team | All |
| OQ-34 | Ownership and format of alert rules | Before OBS-003 acceptance | Operations | OBS-003 |
| OQ-35 | Client registration used for outbound tokens | Blocks FR-030 and FR-032 | IAM team; platform team | FR-030, FR-031, FR-032 |
| OQ-36 | Test issuer against the single-issuer rule | Before test kit release | Security; solution architect | FR-070, SS-IAM-FR-010 |
| OQ-37 | Detecting role changes made outside the Identity Integration API | Blocks end-to-end acceptance of FR-008 | IAM integration team; DGE | FR-008, SS-IAM-FR-021, SS-IAM-FR-056, SS-IAM-FR-062 |
| OQ-38 | Lasting effect of a governance disable | Before go-live of the governance connector | IAM team; DGE | SS-IAM-FR-056 |
| OQ-39 | Use of the SDK in BFFs | Before BFFs adopt the SDK | Solution architect; portal team | FR-005, FR-032 |
| OQ-40 | Public API changes in version 0.x | Before API stability | ADAFSA platform team (template owners) | All |

Short IDs such as FR-001 mean SDK-AUTH-FR-001. Owners are suggestions.

## Details

### OQ-01 Repository, package and type names

- **Level:** Before first publish
- **Suggested owner:** ADAFSA platform team
- **Source:** SRS 11.3, 15; TPL-U10
- **Question:** The SRS says names are indicative and follow the "UDP SDK naming convention", which was not supplied. What are the approved names?
- **Interim rule:** Use DP-01 names.
- **Status:** Open

### OQ-02 Contracts of the other UDP SDKs

- **Level:** Blocks adapter work
- **Suggested owner:** Owners of the Logging, APM, Caching, Messaging, Configuration and Audit Trail SDKs
- **Source:** SRS 1.2, 11.4, Dependencies 5, 6 and 8
- **Question:** Which packages, versions and APIs do these SDKs offer? Configuration and Audit Trail are not in the template's list of SDK repositories. Do they exist yet? SRS 11.3 lets the Messaging SDK read IActorContextProvider, while this SDK needs the Messaging SDK for events. Which package references the other? Should the Messaging and Caching adapters live in their own package, so that workers without events do not pull in both SDKs?
- **Interim rule:** Build against .NET abstractions (DP-02). Adapters wait for the contracts.
- **Status:** Open

### OQ-03 Common SRS content

- **Level:** Blocks the error contract
- **Suggested owner:** Solution architect
- **Source:** REF-01; SRS 2, 13
- **Question:** Please supply the common error envelope schema, the correlation ID header and format, and the deprecation rules (COM-LOG-003, COM-VER-002/005/006).
- **Interim rule:** Build one response writer with a replaceable body shape. Until the schema is known, the correlation ID is the trace ID of the current request activity, which logs and traces also carry. Do not publish a stable version.
- **Status:** Open

### OQ-04 Privileged access below minimum assurance: 403 or 401

- **Level:** Blocks FR-025 acceptance
- **Suggested owner:** Solution architect; security
- **Source:** SRS FR-025 acceptance criterion against FR-028, FR-021 and VE-015
- **Question:** FR-025 says a caller with the admin role but without the required assurance gets 403. FR-028 says a User below the minimum gets 401 step-up. Which applies to a User on a privileged permission? Options: (a) 403, as built now; (b) 403 without the role and 401 when only the level is missing, which changes the FR-025 criterion; (c) a permission may have a privileged requirement or a minimum level, never both, and the administration channel asks for the level at sign-in.
- **Interim rule:** Follow each text literally (DP-08).
- **Status:** Open

### OQ-05 Telling Service, ExternalSystem and channel client tokens apart

- **Level:** Blocks FR-012 and FR-005
- **Suggested owner:** Solution architect; IAM team
- **Source:** SRS FR-005, FR-012, SS-IAM-FR-005, 1.2, 1.5, 12.2, 12.3
- **Question:** The claims map only separates user tokens from application tokens. Which claim or setting marks a UDP workload, a registered external client and a channel client? Auth.* has no setting for it. Which tenant issues workload and external tokens, and what is their IdentityPool? Section 1.2 names a partner and workload pool, while 12.2 allows only Workforce and Customer. Which principal type and actor type does a channel client have? May the audience of an API also be a client ID that signs users in? Which positive claim marks an application token (for Entra the optional claim idtyp, library knowledge)?
- **Interim rule:** Model the rule as an input of the mapping profile. Refuse an unclassified application token (DP-21). IdentityPool stays empty for application callers.
- **Status:** Open

### OQ-06 Public projection of PublicRead

- **Level:** Blocks part of FR-005
- **Suggested owner:** Solution architect
- **Source:** SRS FR-005, 11.3
- **Question:** How does a service declare the public projection, and must the SDK enforce it or only list it? The indicative API has no projection parameter.
- **Interim rule:** The marker carries the declared response type for the start-up list. The service returns that type.
- **Status:** Open

### OQ-07 User tokens on PublicRead, and application tokens on unmarked endpoints

- **Level:** Before FR-005 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-005
- **Question:** May a signed-in user call a PublicRead endpoint? Does an unmarked endpoint reject a Service caller, as "rejects a call without a user token" says?
- **Interim rule:** Literal reading: both are rejected with 401.
- **Status:** Open

### OQ-08 Endpoints that cannot carry a token

- **Level:** Before first deployment
- **Suggested owner:** Solution architect; platform team
- **Source:** SRS FR-005 detail; FR-062
- **Question:** "No endpoint accepts a call without a token", but AKS probes call health endpoints without one. How are probes exempted?
- **Interim rule:** A health endpoint is one mapped with the .NET health check mapping, on any port. The SDK logs a warning when it is not on a separate management port, which is not routed by API Management.
- **Status:** Open

### OQ-09 Transport and protection of the asserted end-user

- **Level:** Blocks FR-015
- **Suggested owner:** ADAFSA; TAMM; solution architect
- **Source:** SRS FR-015, FR-026, Dependency 13
- **Question:** How does TAMM send the asserted user: header, signed token or body? Which fields, which verification levels, which integrity protection?
- **Interim rule:** Build the trust gate and the model only. Keep the feature off.
- **Status:** Open

### OQ-10 Format of the acting-for header

- **Level:** Blocks FR-040
- **Suggested owner:** Solution architect; Delegation Service team
- **Source:** SRS FR-040, 12.4
- **Question:** How are ActingForType and ActingForId written in one header value?
- **Interim rule:** Parser behind an internal interface.
- **Status:** Open

### OQ-11 Delegation resolver contract

- **Level:** Blocks FR-040, FR-041 and FR-044
- **Suggested owner:** Delegation Service team
- **Source:** SRS Dependency 3, Assumption 6
- **Question:** What are the address, schema, authentication and error behaviour of the check? Does a grant list all covered permissions or answer for one?
- **Interim rule:** Use Assumption 6: one check per (subject, acting-for, permission) returning grant and expiry.
- **Status:** Open

### OQ-12 Acting-for context that cannot be checked

- **Level:** Before FR-040 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-040, FR-044, 14.2
- **Question:** What happens when the header is present but delegation is disabled, the endpoint has no permission, or the caller is not a User? Delegation is on by default and then needs a resolver address. Must each service without delegation switch it off?
- **Interim rule:** Reject with 403 AUTH_DELEGATION_DENIED (DP-12).
- **Status:** Open

### OQ-13 Acting-for context on downstream calls

- **Level:** Before FR-032 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS 3.4, FR-032
- **Question:** Should the outbound handler pass the acting-for header to the next UDP service, so that it can verify the context itself? It could be written from the verified context, never copied from the inbound header, as an option per client.
- **Interim rule:** Do not propagate it. Log a warning when a delegated request makes a call in user context.
- **Status:** Open

### OQ-14 Identity fields and time in revocation events

- **Level:** Blocks FR-008
- **Suggested owner:** IAM integration team
- **Source:** SRS FR-008, 11.2
- **Question:** Events carry a "subject identifier" but no issuer or pool, while SubjectId is qualified by issuer. Is the event value the qualified form? Is the timestamp the time of the change or of publication? Entra tokens can carry an issue time a few minutes before the real issue time. What do both tenants send?
- **Interim rule:** Require the qualified form. Treat the timestamp as the time of the change.
- **Status:** Open

### OQ-15 How long revocation times are kept

- **Level:** Blocks FR-008 acceptance
- **Suggested owner:** Solution architect; security
- **Source:** SRS FR-008 detail, FR-001, 14.2
- **Question:** A token can be accepted for 60 minutes plus 5 minutes of clock skew, but revocation times are kept for 60 minutes. There is also no SDK setting for token lifetime. Do the tenants really limit the lifetime to 60 minutes?
- **Interim rule:** Keep them for 60 minutes plus the clock skew (DP-09).
- **Status:** Open

### OQ-16 Revocation event distribution, lag and cache loss

- **Level:** Blocks FR-008
- **Suggested owner:** Messaging SDK team; solution architect
- **Source:** SRS FR-008, Dependency 5
- **Question:** Does every instance receive every event? How is lag measured when no events flow? What happens if the shared cache is unavailable? Can the Caching SDK read the whole recent set at once, as DP-09 needs? If not, entries per time bucket would be needed. Can the Messaging SDK deliver an event to every instance and report an empty receive? Are the limits for repeated delivery longer than a cache outage? Does the Caching SDK offer an atomic add or compare-and-set? Without one, two consumers can overwrite each other. Is the transport a queue or a log with checkpoints?
- **Interim rule:** One consumer per service writes to the shared cache (DP-09). On cache loss continue with known data and report degraded.
- **Status:** Open

### OQ-17 Source of the workforce assurance level and orgUnit

- **Level:** Before integration test
- **Suggested owner:** IAM team; DGE
- **Source:** SRS SS-IAM-FR-016, SS-IAM-FR-024, 12.3
- **Question:** SS-IAM-FR-016 says tokens carry `acr`. The claims map uses `amr` for workforce tokens. Will the access token versions in use contain `amr` and `orgUnit`?
- **Interim rule:** Follow the claims map in 12.3. Missing means Basic. The literal `amr` and `acr` values are taken from the token measurement of TASK-004 and confirmed by the IAM team before the integration test.
- **Status:** Open

### OQ-18 Claims missing from the claims map

- **Level:** Before principal freeze
- **Suggested owner:** IAM team; solution architect
- **Source:** SRS 12.2, 12.3
- **Question:** Which claims feed TokenIdHash (required) and DisplayName? Which hash is used? What happens when a required field is missing?
- **Interim rule:** TokenIdHash: SHA-256 of the token identifier claim named in the profile (Entra: `uti`). DisplayName: `name`, optional. Reject a token that lacks a required field with 401.
- **Status:** Open

### OQ-19 Current environment and the tenant used by UAT

- **Level:** Blocks FR-007 acceptance
- **Suggested owner:** Platform team; IAM team
- **Source:** SRS FR-007, SEC-003, SS-IAM-FR-002, SS-IAM-FR-008, 15
- **Question:** Where does the SDK read the current environment? There are only production and non-production External ID tenants, and UAT refuses non-production issuers. Which tenant does UAT use?
- **Interim rule:** Read the .NET host environment name. Treat an unknown name as protected (DP-07).
- **Status:** Open

### OQ-20 Calls to external systems

- **Level:** Before FR-034 acceptance
- **Suggested owner:** Solution architect; integration teams
- **Source:** SRS FR-034, 14.2
- **Question:** External calls use "the credentials registered for that integration", but no setting holds them and "the SDK needs no secrets". An External client with no mode would default to on-behalf-of in user context. Is that allowed?
- **Interim rule:** No user token to an External client. With no mode, the SDK attaches nothing (DP-13).
- **Status:** Open

### OQ-21 On-behalf-of calls from background work

- **Level:** Before FR-032 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-011, FR-032
- **Question:** The principal flows into background work. Must on-behalf-of calls also work after the request has ended? Options: get the downstream token before the request ends, or use the long-running on-behalf-of function of MSAL.
- **Interim rule:** Not supported; raise the typed exception (DP-18).
- **Status:** Open

### OQ-22 Package signing

- **Level:** Blocks production release
- **Suggested owner:** ADAFSA; template owners
- **Source:** SRS 15 against TPL-25
- **Question:** The SRS release pipeline signs packages. The template ships unsigned packages and says signing needs a separate approval. Who provides signing?
- **Interim rule:** Publish unsigned for internal use only.
- **Status:** Open

### OQ-23 Health with several issuers

- **Level:** Before FR-062 acceptance
- **Suggested owner:** Solution architect; operations
- **Source:** SRS FR-062
- **Question:** Is the service unhealthy when one of several issuers has no valid keys, or only when none has? Which probe uses the result?
- **Interim rule:** Degraded when some issuers have no valid keys, unhealthy when none has. Only a startup probe uses "keys not loaded" and "revocation set not loaded". Running instances stay ready, answer 503 and report unhealthy as a signal only. Never liveness.
- **Status:** Open

### OQ-24 Settings refreshed without restart

- **Level:** Before configuration freeze
- **Suggested owner:** Solution architect
- **Source:** SRS 11.4, 14.2
- **Question:** Section 11.4 says settings are refreshed "where marked", but 14.2 marks none. Which are dynamic? There is also no setting for the key refresh interval and its rate limit (FR-002), and no default for Auth.Logging.SuccessEvents outside PROD.
- **Interim rule:** Read all settings at start-up. Use the Microsoft library defaults for key refresh. Success events are off everywhere unless set.
- **Status:** Open

### OQ-25 Resilience values

- **Level:** Blocks FR-035 acceptance
- **Suggested owner:** Platform team
- **Source:** SRS FR-035, 14.2
- **Question:** What are the "platform default" timeouts, retries and circuit-breaker limits?
- **Interim rule:** Make the policy name and values configurable; ship no invented defaults.
- **Status:** Open

### OQ-26 Minimum assurance in code and in settings

- **Level:** Before FR-021 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-021, 11.3
- **Question:** AddPermission accepts an assurance level and Auth.Assurance.MinimumByPermission sets one. Which wins?
- **Interim rule:** The higher level applies (DP-10).
- **Status:** Open

### OQ-27 Assurance of application callers and asserted users

- **Level:** Before FR-021 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-015, FR-021, FR-028
- **Question:** Application tokens have no level, so they count as Basic and always fail a minimum. Is that intended? May the asserted user's level satisfy it?
- **Interim rule:** Literal reading: 403 for application callers. The asserted level never satisfies a requirement.
- **Status:** Open

### OQ-28 Audit actor for asserted users; CustomerContext for staff

- **Level:** Before FR-043 acceptance
- **Suggested owner:** Audit Trail SDK team; solution architect
- **Source:** SRS FR-042, FR-043
- **Question:** Should audit show the asserted TAMM user? Which CustomerContext value does a workforce user or an application get?
- **Interim rule:** Audit actor stays Integration. CustomerContext is empty outside the Customer pool.
- **Status:** Open

### OQ-29 Identity fields of the message envelope

- **Level:** Blocks FR-045
- **Suggested owner:** Messaging SDK team; Audit Trail SDK team
- **Source:** SRS FR-045, 10
- **Question:** Which envelope fields carry actor, actor type, display name and on-behalf-of? Who is trusted to write them?
- **Interim rule:** Adapter interface only.
- **Status:** Open

### OQ-30 Unknown key while metadata is unreachable

- **Level:** Before FR-052 acceptance
- **Suggested owner:** Solution architect
- **Source:** SRS FR-002, FR-052, VE-003, VE-009
- **Question:** Cached keys are valid but do not contain the token's key, and refresh fails. Is that 401 or 503?
- **Interim rule:** 503, because validation could not be completed. The request is refused either way.
- **Status:** Open

### OQ-31 Documents and decisions referred to but not supplied

- **Level:** Before design approval
- **Suggested owner:** Solution architect
- **Source:** SRS 1.3, 1.4, 2.1
- **Question:** ADR-IAM-05, 06 and 08 to 13, CONF-001, 002, 004 and 010, GAP-CMP-003 and CONFLICT-IAM-001 are cited without content. Are the four deviation decision records approved?
- **Interim rule:** Use only what the SRS itself states.
- **Status:** Open

### OQ-32 Second issuer and performance baseline

- **Level:** Blocks NFR-001 acceptance
- **Suggested owner:** QA; solution architect
- **Source:** SRS NFR-001, NFR-007
- **Question:** Which product is the second issuer for the conformance suite? On which hardware and load is the 2 ms target measured? Does NFR-007 also cover outbound tokens?
- **Interim rule:** In-process second issuer with different claim names (DP-17). Record the test machine with each result.
- **Status:** Open

### OQ-33 Engineering conventions the template does not define

- **Level:** Before first code review
- **Suggested owner:** ADAFSA platform team
- **Source:** TPL-U1 to TPL-U9
- **Question:** Which code style, test framework, folder layout, banned symbols and coverage target apply to UDP SDKs?
- **Interim rule:** Ask for an existing SDK repository as a model. Values in this baseline are proposals.
- **Status:** Open

### OQ-34 Ownership and format of alert rules

- **Level:** Before OBS-003 acceptance
- **Suggested owner:** Operations
- **Source:** SRS OBS-003
- **Question:** Who deploys the alert rules, in which format, and where are thresholds kept?
- **Interim rule:** Document signals and rule logic. Leave thresholds empty.
- **Status:** Open

### OQ-35 Client registration used for outbound tokens

- **Level:** Blocks FR-030 and FR-032
- **Suggested owner:** IAM team; platform team
- **Source:** SRS FR-030, FR-032, 14.2
- **Question:** Token acquisition needs a client ID and tenant. On-behalf-of must run in the tenant that issued the user token, so a service may need one registration per tenant. Auth.* has no setting for these. Is the workload identity an app registration that is also the audience of the API? A managed identity cannot do on-behalf-of (library knowledge).
- **Interim rule:** Workload tokens use the AKS Workload Identity values. On-behalf-of runs only when the AKS client ID is the application behind the configured audience of the issuer that validated the token (client ID or App ID URI). The SDK checks this at start-up and logs the result. Otherwise the call fails with the typed exception, never with the workload token.
- **Status:** Open

### OQ-36 Test issuer against the single-issuer rule

- **Level:** Before test kit release
- **Suggested owner:** Security; solution architect
- **Source:** SRS FR-070, SEC-001, SS-IAM-FR-010
- **Question:** SEC-001 forbids the SDK to issue tokens, and SS-IAM-FR-010 allows no other issuer in the platform. FR-070 requires a test token issuer for DEV and TEST. Is this an accepted exception?
- **Interim rule:** Yes, in DEV and TEST only. The issuer lives in the test kit package and uses the Microsoft libraries.
- **Status:** Open

### OQ-37 Detecting role changes made outside the Identity Integration API

- **Level:** Blocks end-to-end acceptance of FR-008
- **Suggested owner:** IAM integration team; DGE
- **Source:** SRS SS-IAM-FR-021, SS-IAM-FR-056, SS-IAM-FR-062, Assumption 11
- **Question:** The governance tool can write assignments to the workforce tenant directly. How does a direct write, a group move or a privileged activation become a RoleAssignmentChanged event within 5 minutes?
- **Interim rule:** The SDK acts on the events it receives. Changes without an event last until the token expires.
- **Status:** Open

### OQ-38 Lasting effect of a governance disable

- **Level:** Before go-live of the governance connector
- **Suggested owner:** IAM team; DGE
- **Source:** SRS SS-IAM-FR-056, FR-008
- **Question:** Disable acts on UDP access only, while the ADGov account stays active. The SDK rejects tokens issued before the event. What stops the user from getting a new token?
- **Interim rule:** None in the SDK. IAM must block token issue or remove the role assignments.
- **Status:** Open

### OQ-39 Use of the SDK in BFFs

- **Level:** Before BFFs adopt the SDK
- **Suggested owner:** Solution architect; portal team
- **Source:** SRS 1.2, SS-IAM-FR-080, FR-005, FR-032, SDK-AUTH-UC-002, SDK-AUTH-UC-005
- **Question:** SRS 1.2 names BFFs first among the users of the SDK. Their browser endpoints carry a session cookie and no token, and sign-in endpoints have no user yet. Does a BFF use the whole SDK, or only outbound identity and the principal? Where does the outbound part get the user token of the session?
- **Interim rule:** Browser-facing BFF endpoints are not covered. A BFF host does not call AddUdpAuth or UseUdpAuth. It may use AddUdpAuthCore for workload calls only.
- **Status:** Open

### OQ-40 Public API changes in version 0.x

- **Level:** Before API stability
- **Suggested owner:** ADAFSA platform team (template owners)
- **Source:** sdk-package.yml lines 101 to 111; TPL-04; TPL-12
- **Question:** The pull request gate needs a higher major version for any removed or changed public member, while the version base stays `0.1`. May an SDK with major version 0 change its API without a major version change?
- **Interim rule:** Snapshots only grow until the stability decision (DP-27).
- **Status:** Open
