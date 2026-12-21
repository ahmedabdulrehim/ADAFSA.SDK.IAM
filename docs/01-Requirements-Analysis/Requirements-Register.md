# Requirements Register

Source: SRS-SS-IAMAUTH v1.2 (14.12.2026). Requirement, detail and acceptance texts are copied from the SRS without change.
Acceptance criterion IDs (`...-AC1`) are labels added here; the SRS does not number its criteria.
Non-functional, security and observability rows have no separate acceptance criteria in the SRS.

Analysis of each item is in [Requirements-Analysis.md](Requirements-Analysis.md).

## Part A: Identity & Access Service

### SS-IAM-FR-001 Workforce identity pool

Priority: Must. Type: Functional. SRS page 17. Architecture reference: PHY-12.2-01/02/04; LOG-7.3.2.1

> IAM shall provide a workforce identity pool on Microsoft Entra ID, in the ADGov tenant managed by DGE, for ADAFSA staff, inspectors, administrators and operators, with single sign-on and multi-factor authentication for all users.

Details:

- Realization: the Abu Dhabi Government (ADGov) Entra ID tenant managed by DGE, with the UDP administrative unit, Privileged Identity Management and application roles per application registration (DR-04). UDP creates no staff accounts.

Acceptance criteria:

- `SS-IAM-FR-001-AC1`: A staff member signs in to a UDP private channel with the ADGov account and MFA; no second staff account exists.

### SS-IAM-FR-002 Customer identity pool

Priority: Must. Type: Functional. SRS page 18. Architecture reference: PHY-12.2; LOG-7.3.2.1; DR-04

> IAM shall provide a customer identity pool for individual customers, with or without Emirates ID, and company representatives, with self-service sign-up and sign-in user flows in Arabic and English, realized on Microsoft Entra External ID.

Details:

- Separate External ID tenants for production and non-production (FR-008).
- Every account belongs to one natural person. A company never signs in, and shared accounts are not allowed.

Acceptance criteria:

- `SS-IAM-FR-002-AC1`: A new customer completes sign-up in Arabic or English and receives a customer account in the External ID tenant of the environment.
- `SS-IAM-FR-002-AC2`: No customer account is registered to a company or shared by several persons.

### SS-IAM-FR-003 UAE PASS federation

Priority: Must. Type: Functional. SRS page 18. Architecture reference: LOG-7.3.2.1; DR-05

> The customer pool shall federate with UAE PASS through OpenID Connect (SAML 2.0 as fallback). The UAE PASS user type shall be mapped to the assurance level claim (FR-016), and the account shall be keyed by its subject identifier and linked to the customer Profile ID by Customer MDM (FR-063).

Details:

- The federation is proven in the UAE PASS staging environment before UAT.
- The Emirates ID number is not used as the account key; it is held by Customer MDM (SEC-004).
- UAE PASS is the default external route; other routes are allowed only through FR-007.

Acceptance criteria:

- `SS-IAM-FR-003-AC1`: A UAE PASS user signs in, and the access token carries the assurance level derived from the UAE PASS user type.

### SS-IAM-FR-004 Further identity providers

Priority: Should. Type: Functional. SRS page 18. Architecture reference: PHY-5.5-06/07

> IAM shall be able to federate with further approved identity providers through OpenID Connect or SAML 2.0 without changes to UDP services.

Acceptance criteria:

- `SS-IAM-FR-004-AC1`: Adding a test OpenID Connect provider to the customer pool needs no change in any UDP service.

### SS-IAM-FR-005 External system clients

Priority: Must. Type: Functional. SRS page 18. Architecture reference: PHY-12.2-05; LOG-7.2.2; PHY-12.5

> External systems shall be registered as confidential clients with certificate credentials. Client secrets are allowed only by approved exception, with a maximum lifetime (default 6 months) and storage in Key Vault.

Details:

- External systems are clients, not an identity pool; the Auth SDK maps them to principal type ExternalSystem (SDK-AUTH-FR-012).

Acceptance criteria:

- `SS-IAM-FR-005-AC1`: A token request with an expired certificate is refused (VE-004).

### SS-IAM-FR-006 Workload identity per service

Priority: Must. Type: Functional. SRS page 19. Architecture reference: PHY-12.3-03/04; COM-SEC-001

> Each deployable UDP service shall have its own workload identity through AKS Workload Identity federation. Shared service identities and stored client secrets for UDP workloads are not allowed.

Details:

- The Auth SDK uses this identity for outbound calls (SDK-AUTH-FR-030, FR-031).

Acceptance criteria:

- `SS-IAM-FR-006-AC1`: Every service in a cluster has its own federated credential; no workload client secret exists in Key Vault.

### SS-IAM-FR-007 Alternative sign-in route

Priority: Must. Type: Functional. SRS page 19. Architecture reference: LOG-7.3.2.1-02; ADR-IAM-06

> Users who cannot use UAE PASS may use the alternative sign-in route: a local account in the customer pool with e-mail or mobile one-time code verification and MFA, at the lowest assurance level. The route shall be enabled per approved population and period by setting, after ADAFSA Information Security approval with DGE, and shall be off by default.

Details:

- Accounts on this route receive AssuranceLevel Basic and IdentityProvider Local (FR-016). A registration through this route is Non-Verified: the consuming registration service sends it to officer review before a Profile ID is created.
- One account per natural person. The account never acts for a company on its own; company rights come only from a verified acting-for context (SDK-AUTH-FR-040).
- The passport number is collected by the consuming registration service, not by IAM. Setting: Alternative sign-in route (Configuration).

Acceptance criteria:

- `SS-IAM-FR-007-AC1`: With the route off, the sign-up page offers UAE PASS only.
- `SS-IAM-FR-007-AC2`: A user signed in through the route receives Basic and gets a step-up response on an operation that needs Verified (SDK-AUTH-FR-028).

### SS-IAM-FR-008 Tenants per environment class

Priority: Must. Type: Functional. SRS page 19. Architecture reference: PHY-12.2-01; DR-04

> Production and non-production identities shall be kept apart: separate External ID tenants for production and non-production, and separate application registrations per environment in the workforce tenant.

Details:

- The Auth SDK refuses non-production issuers in UAT, PROD and DR (SDK-AUTH-FR-007).
- Application registrations in the workforce tenant are created by DGE per environment on request (FR-020).

Acceptance criteria:

- `SS-IAM-FR-008-AC1`: A test customer account cannot sign in to the production public portal.

### SS-IAM-FR-009 Legacy account proof and link

Priority: Should. Type: Functional. SRS page 20. Architecture reference: PHY-18.8-02; LOG-7.3.2.1-08; ADR-IAM-12

> After sign-in with UAE PASS or the alternative sign-in route, a user shall be able to prove control of a legacy account once, by a one-time code sent to the verified contact on file for that account, and the legacy account shall then be linked to the user's Profile ID through Customer MDM.

Details:

- Customer MDM links the legacy record with the match key (Emirates ID and date of birth, or Unified Number and date of birth) (FR-063). No link is made on e-mail address or user name, and accounts are never merged automatically.
- No legacy password is imported, stored or checked. The legacy user name is kept in Customer MDM as a legacy alias.
- Enabled per legacy source by setting (Legacy account linking); default Off. A source is enabled once its migration scope is confirmed.
- Every proof attempt and link is audited (FR-064).

Acceptance criteria:

- `SS-IAM-FR-009-AC1`: With linking enabled for a source, a user enters the one-time code sent to the contact on file and the legacy account is linked to one Profile ID.
- `SS-IAM-FR-009-AC2`: No step of the flow asks for a legacy password; with the setting off, no linking is offered.

### SS-IAM-FR-010 Single token source

Priority: Must. Type: Functional. SRS page 20. Architecture reference: LOG-7.3.2.1; COM-AUTHN-005

> IAM shall be the single source of ID and access tokens for all UDP channels and services. No other token issuer is allowed in the platform.

Acceptance criteria:

- `SS-IAM-FR-010-AC1`: The Auth SDK issuer list of every service contains only the IAM tenants of its environment.

### SS-IAM-FR-011 Supported flows

Priority: Must. Type: Functional. SRS page 20. Architecture reference: PHY-18.8

> IAM shall support these OAuth 2.0 / OpenID Connect flows: authorization code with PKCE for web (confidential client in the BFF) and mobile (public client); client credentials for workloads and external systems; on-behalf-of for downstream calls to a different audience. Implicit and password flows shall be disabled.

Acceptance criteria:

- `SS-IAM-FR-011-AC1`: A request using the implicit or password flow is refused by the tenant.

### SS-IAM-FR-012 API resources, scopes and audiences

Priority: Must. Type: Functional. SRS page 21. Architecture reference: PHY-18.8-06; RFC 9700 audience restriction; ADR-IAM-13

> UDP APIs shall be registered as API resources with delegated scopes and application roles: one API audience per service boundary, so a user token is exchanged on behalf of the user for each downstream audience, and separate resources where isolation is required.

Details:

- The audience design drives the Auth SDK outbound mode: on-behalf-of per downstream audience by default; forwarding only by approved setting for calls inside one service boundary (SDK-AUTH-FR-032).

Acceptance criteria:

- `SS-IAM-FR-012-AC1`: A user token for one audience is rejected by a UDP service registered under another audience; the caller obtains an on-behalf-of token for it.

### SS-IAM-FR-013 Token lifetimes

Priority: Must. Type: Functional. SRS page 21. Architecture reference: PHY-18.8 (token lifecycle management)

> Access tokens shall have a short lifetime (default 60 minutes) and expire automatically. Session and refresh token lifetimes shall be set per channel.

Acceptance criteria:

- `SS-IAM-FR-013-AC1`: An access token is rejected after its expiry plus the allowed clock skew.

### SS-IAM-FR-014 Signing key rollover

Priority: Must. Type: Functional. SRS page 21. Architecture reference: PHY-18.8-10

> Signing keys shall be rotated by the identity platform and published through OpenID Connect metadata, so validators pick up new keys automatically.

Acceptance criteria:

- `SS-IAM-FR-014-AC1`: After a key rollover, API Management and the Auth SDK accept tokens signed with the new key without restart (SDK-AUTH-FR-002).

### SS-IAM-FR-015 Claims for the UDP principal

Priority: Must. Type: Functional. SRS page 21. Architecture reference: PHY-18.9; CONF-004

> Access tokens shall contain the claims needed for the UDP principal (chapter Data Requirements). National ID numbers, phone numbers and other Sensitive attributes shall not be placed in access tokens.

Acceptance criteria:

- `SS-IAM-FR-015-AC1`: A decoded access token contains no Emirates ID number or phone number.

### SS-IAM-FR-016 Assurance level claim

Priority: Must. Type: Functional. SRS page 21. Architecture reference: LOG-7.3.2.1-02; DR-05

> Tokens shall carry an assurance level claim (acr) with one of three values, Basic, Verified or High, reflecting MFA and the verification level of the identity provider, so APIs can require a minimum level. A missing or unknown level shall be Basic.

Details:

- Customer pool: UAE PASS SOP1, the alternative sign-in route and an unknown level map to Basic; UAE PASS SOP2 maps to Verified; UAE PASS SOP3 maps to High.
- Workforce pool: sign-in with MFA maps to Verified; a phishing-resistant method maps to High.
- The login method is carried in IdentityProvider (UAE PASS or Local). A TAMM asserted user is mapped the same way (SDK-AUTH-FR-015).

Acceptance criteria:

- `SS-IAM-FR-016-AC1`: A token of a UAE PASS SOP2 user carries Verified; a token without a recognised level is read as Basic.

### SS-IAM-FR-017 Claims enrichment

Priority: Should. Type: Functional. SRS page 22. Architecture reference: Architect's decision

> Where a required claim cannot be produced by static claims mapping, IAM shall provide a claims enrichment endpoint called by the identity platform at token issuing. It shall respond within the platform timeout and add only identity claims, not business data.

Details:

- At sign-in the endpoint passes Emirates ID and date of birth received from UAE PASS to the Customer MDM link interface (FR-063); they are not added as claims.

Acceptance criteria:

- `SS-IAM-FR-017-AC1`: With the endpoint timing out, sign-in fails closed with a generic error (VE-005).

### SS-IAM-FR-020 Roles and scopes as code

Priority: Must. Type: Functional. SRS page 22. Architecture reference: LOG-7.3.2.1; SEC-005

> Application roles and scopes shall be defined per API resource by the owning service team and applied after IAM review: in the External ID tenants through the configuration-as-code pipeline, and in the workforce tenant through a versioned request pack kept in Git and applied by DGE. Manual changes in the portal shall not be the normal path.

Details:

- The role and permission catalogue of each service is delivered per wave (Out of Scope).
- Drift detection covers the External ID tenants and UDP resources. For the workforce tenant, the request pack is compared with the objects DGE reports.

Acceptance criteria:

- `SS-IAM-FR-020-AC1`: A new application role appears in an External ID tenant only through an approved pipeline run, and in the workforce tenant only through an approved DGE request from the request pack.

### SS-IAM-FR-021 Group-based workforce roles

Priority: Must. Type: Functional. SRS page 22. Architecture reference: PHY-12.2

> Workforce role assignment shall be group based. Groups shall reflect the ADAFSA organizational structure and be maintained from the authoritative workforce source and governed by the DGE identity governance tool.

Details:

- Role assignments for UDP applications are requested, approved and certified in the identity governance tool, which writes them to the workforce tenant as group or application-role assignments (FR-052, FR-056).

Acceptance criteria:

- `SS-IAM-FR-021-AC1`: Moving a user to another group changes the application roles in the next token; tokens issued before the change are rejected within 5 minutes (SDK-AUTH-FR-008).

### SS-IAM-FR-022 Roles in tokens, not groups

Priority: Must. Type: Functional. SRS page 23. Architecture reference: Architect's decision

> Tokens shall carry application roles, not raw group lists, to keep token size bounded.

Acceptance criteria:

- `SS-IAM-FR-022-AC1`: A user in more than 100 groups receives a token with application roles only.

### SS-IAM-FR-023 Default customer role

Priority: Should. Type: Functional. SRS page 23. Architecture reference: LOG-7.3.2.1-05; Architect's decision

> Customer pool users shall receive a default customer role at registration. Elevated rights for business representatives shall come from delegation, not from extra IAM roles.

Acceptance criteria:

- `SS-IAM-FR-023-AC1`: A newly registered customer token carries only the default customer role.

### SS-IAM-FR-024 Organizational units

Priority: Must. Type: Functional. SRS page 23. Architecture reference: PHY-12.2; Content Sphere CMS SRS SS-UCMS-FR-032/033; Architect's decision

> IAM shall hold the ADAFSA organizational-unit hierarchy for workforce users (unit identifier, parent unit, name) from the authoritative workforce source, and shall issue the user's organizational-unit identifier as a token claim (orgUnit).

Details:

- Consumers such as the CMS audience groups use the unit and its ancestors together with roles; the unit tree is read through the Identity Integration API (FR-055), never copied into consumer data.
- The claim carries the unit identifier only; names and the tree are not in tokens.
- orgUnit comes from the ADGov directory as fed by the ADAFSA HR master, through a directory extension attribute registered by DGE (Dependency 2).

Acceptance criteria:

- `SS-IAM-FR-024-AC1`: A staff token carries orgUnit; the Identity Integration API returns the ancestors of that unit.

### SS-IAM-FR-030 Just-in-time privileged roles

Priority: Must. Type: Functional. SRS page 23. Architecture reference: PHY-12.2-07

> Privileged roles (identity administration, platform administration, production deployment, Key Vault administration) shall be granted just in time with approval, a time limit and justification, using separate administrative accounts and phishing-resistant MFA.

Details:

- Realized with Entra Privileged Identity Management: by UDP in the External ID tenants; by DGE in the workforce tenant, through the ADAFSA privileged access request process.

Acceptance criteria:

- `SS-IAM-FR-030-AC1`: A privileged role activation without approval is not possible; each activation is time-limited and alerted (FR-072).

### SS-IAM-FR-031 Access reviews

Priority: Should. Type: Functional. SRS page 24. Architecture reference: Architect's decision

> Privileged and workforce role assignments shall be reviewed periodically (default quarterly for privileged roles, half-yearly for workforce roles). Workforce certification campaigns on UDP roles run in the identity governance tool.

Acceptance criteria:

- `SS-IAM-FR-031-AC1`: Review campaigns run on the configured cycle and remove unconfirmed assignments.

### SS-IAM-FR-032 Emergency access accounts

Priority: Must. Type: Functional. SRS page 24. Architecture reference: Architect's decision

> Two emergency access accounts shall exist per External ID tenant, excluded from Conditional Access lockout, with credentials held under dual control and every sign-in alerted.

Details:

- In the workforce tenant, emergency access is held by DGE under its own policy; UDP holds no emergency account there.

Acceptance criteria:

- `SS-IAM-FR-032-AC1`: A sign-in with an emergency account raises an alert within minutes.

### SS-IAM-FR-040 Acting user only

Priority: Must. Type: Functional. SRS page 24. Architecture reference: LOG-7.3.2.1-05; LOG-7.3.3

> IAM shall identify the acting user only. Delegation relationships are stored and decided by the Empowerment & Delegation Service and checked per request by the Auth SDK. IAM shall not issue tokens on behalf of organizations.

Details:

- Delegation relationships and their lifecycle are specified in the Delegation service SRS (Dependency 3).

Acceptance criteria:

- `SS-IAM-FR-040-AC1`: No token carries an establishment identity as subject.

### SS-IAM-FR-041 TAMM as a channel

Priority: Should. Type: Functional. SRS page 25. Architecture reference: LOG-7.2.2-02; DR-06

> TAMM shall be registered as an external client and treated as a channel, not as an identity provider. UDP shall not accept TAMM user tokens as UDP user tokens and shall offer no TAMM token exchange.

Details:

- Two patterns: (a) service-to-service through the External / Gov gateway with an asserted end-user context (SDK-AUTH-FR-015), under an ADAFSA-TAMM trust agreement; (b) hand-over to the UDP portal with UAE PASS single sign-on.
- The asserted user carries the TAMM verification level and login method, mapped to AssuranceLevel (SDK-AUTH-FR-015).

Acceptance criteria:

- `SS-IAM-FR-041-AC1`: A TAMM-issued user token presented to a UDP API is rejected with 401.

### SS-IAM-FR-050 Identity profile

Priority: Must. Type: Functional. SRS page 25. Architecture reference: LOG-7.3.2.1-04

> The Identity Integration API shall return the identity profile of the calling user (UDP principal fields and identity attributes), excluding business data.

Acceptance criteria:

- `SS-IAM-FR-050-AC1`: GET /api/v1/identity/me returns the profile of the token subject only.

### SS-IAM-FR-051 Local token validation

Priority: Should. Type: Functional. SRS page 25. Architecture reference: LOG-7.3.2.1-04; DR-03; DEV-004

> Consumers shall validate access tokens locally (signature, issuer, audience, lifetime) through the Auth SDK or API Management. The Identity Integration API shall not offer token introspection.

Details:

- A non-.NET component validates JWTs locally with a maintained OpenID Connect library under the same rules (deviation DEV-004).

Acceptance criteria:

- `SS-IAM-FR-051-AC1`: The Identity Integration API has no introspection endpoint.

### SS-IAM-FR-052 User lookup and role administration

Priority: Must. Type: Functional. SRS page 25. Architecture reference: LOG-7.3.2.1

> The Identity Integration API shall provide user lookup (display identity by subject identifier) and role assignment management (search, assign, remove) for the Admin Portal User Management module, restricted to authorized administrators. Admin Portal modules shall not keep their own role or permission store.

Details:

- Roles such as System Administrator and permissions such as Manage Notifications are IAM application roles.
- Roles governed by the identity governance tool are read-only through this API; assign and remove apply only to roles not governed there (FR-056).

Acceptance criteria:

- `SS-IAM-FR-052-AC1`: An administrator without the IAM administration role receives 403 on role assignment.
- `SS-IAM-FR-052-AC2`: An assign or remove request for a role governed by the identity governance tool is rejected with 403.

### SS-IAM-FR-053 Protected API

Priority: Must. Type: Functional. SRS page 26. Architecture reference: COM-AUTHN-001; COM-AUTHZ-002

> The Identity Integration API shall be protected by the Auth SDK and exposed only through API Management.

Acceptance criteria:

- `SS-IAM-FR-053-AC1`: A direct call to the API without a token is rejected with 401.

### SS-IAM-FR-054 Common API rules

Priority: Must. Type: Functional. SRS page 26. Architecture reference: COM-VER-001; COM-LOG-003

> The Identity Integration API shall follow the Common SRS rules for API versioning (/api/v{major}), error envelope and correlation.

Acceptance criteria:

- `SS-IAM-FR-054-AC1`: Every error response uses the common envelope with a correlation ID.

### SS-IAM-FR-055 Organizational-unit queries

Priority: Should. Type: Functional. SRS page 26. Architecture reference: Architect's decision

> The Identity Integration API shall return an organizational unit with its ancestors and children, read-only, for authorized services.

Acceptance criteria:

- `SS-IAM-FR-055-AC1`: A query for a unit returns the same ancestor chain that the workforce source holds.

### SS-IAM-FR-056 Identity governance connector

Priority: Must. Type: Functional. SRS page 26. Architecture reference: LOG-7.3.2.1; PHY-12.2; ADR-IAM-09

> The Identity Integration API shall offer a connector interface for the DGE identity governance tool over REST, secured with OAuth 2.0 client credentials: account aggregation, entitlement aggregation, account create, enable, disable and unlock, and entitlement add and remove, where entitlements are UDP application roles.

Details:

- Scope: workforce users with access to UDP applications. Create registers UDP access for an existing ADGov identity; no staff credential is created (FR-001).
- Disable and enable act on UDP access only and raise IdentityDisabled or IdentityEnabled (FR-062); unlock clears a UDP access block. Password reset is not offered; UDP holds no staff passwords.
- Every operation is audited (FR-064). The caller is the OAuth 2.0 client of the identity governance tool registered in the workforce tenant.

Acceptance criteria:

- `SS-IAM-FR-056-AC1`: The identity governance tool aggregates UDP accounts and roles, adds a role and removes it again; each change shows in the next token and in one audit event.
- `SS-IAM-FR-056-AC2`: A call without a valid token of the registered client is rejected with 401.

### SS-IAM-FR-060 Workforce leaver

Priority: Must. Type: Functional. SRS page 27. Architecture reference: PHY-12.2; Architect's decision

> When a workforce user leaves or is disabled in the authoritative source, sign-in shall be blocked, sessions and refresh tokens revoked and role assignments removed within the agreed time (default 1 hour). Issued access tokens expire within their lifetime (FR-013).

Details:

- Flow in Figure 6.

Acceptance criteria:

- `SS-IAM-FR-060-AC1`: One hour after a leaver is processed, the user cannot sign in and holds no UDP role.

### SS-IAM-FR-061 Customer self-service

Priority: Should. Type: Functional. SRS page 27. Architecture reference: Architect's decision

> Customers shall be able to maintain the identity attributes that their sign-in route does not supply and request deactivation of their account, in line with ADAFSA data protection policy. Attributes supplied by UAE PASS shall be read-only and refreshed at each sign-in.

Acceptance criteria:

- `SS-IAM-FR-061-AC1`: A deactivation request disables the account and raises IdentityDisabled.

### SS-IAM-FR-062 Identity lifecycle events

Priority: Must. Type: Functional. SRS page 27. Architecture reference: LOG event rules; PHY-18.9; Messaging SDK SRS

> IAM shall publish identity lifecycle events (IdentityRegistered, IdentityDisabled, IdentityEnabled, RoleAssignmentChanged, OrgUnitChanged) through the Messaging SDK for consumers such as Customer MDM, the Empowerment & Delegation Service and the Auth SDK. Events carry identifiers only, never tokens or Sensitive attributes.

Details:

- Publishing uses the Messaging SDK outbox; event schemas are kept in Git and published to the Event Hubs Schema Registry (CONF-010).

Acceptance criteria:

- `SS-IAM-FR-062-AC1`: A disabled user produces one IdentityDisabled event with the subject identifier only.

### SS-IAM-FR-063 Customer MDM link

Priority: Must. Type: Functional. SRS page 28. Architecture reference: LOG-7.3.2.1

> The subject identifier issued by IAM shall be the external identity reference held by Customer MDM, which links it to the customer Profile ID with the match key (Emirates ID and date of birth, or Unified Number and date of birth). IAM shall not store customer business profile data.

Details:

- A match conflict goes to manual resolution in Customer MDM. Accounts are never merged automatically, and never on e-mail address or user name.
- At sign-in the integration component sends Emirates ID and date of birth from UAE PASS to the Customer MDM link interface, server to server. These values are never placed in tokens, events or logs and are not stored in IAM.

Acceptance criteria:

- `SS-IAM-FR-063-AC1`: A Customer MDM record links to exactly one IAM subject identifier.
- `SS-IAM-FR-063-AC2`: IAM never merges two accounts with different subject identifiers.

### SS-IAM-FR-064 Audit of identity administration

Priority: Must. Type: Functional. SRS page 28. Architecture reference: Audit Trail SDK SRS SDK-AUD-FR-004; LOG audit rule

> Identity administration actions performed through the Identity Integration API (role assignment changes, account deactivation) shall be recorded as business audit events through the Audit Trail SDK. Identity platform logs stay in Log Analytics (FR-070).

Details:

- The actor context comes from the Auth SDK (SDK-AUTH-FR-043).

Acceptance criteria:

- `SS-IAM-FR-064-AC1`: A role removal produces one audit event with actor, target subject and correlation ID.

### SS-IAM-FR-065 Disable and enable customer accounts

Priority: Must. Type: Functional. SRS page 28. Architecture reference: LOG-7.3.2.1; SS-IAM-FR-062, 064

> The Identity Integration API shall let authorized administrators disable and enable a customer account. Each change shall be audited and shall raise IdentityDisabled or IdentityEnabled.

Details:

- Identity state is Enabled or Disabled, held in the identity platform only. UDP access status and dormancy rules belong to the consuming services.
- A disabled account cannot sign in, and its existing tokens are rejected through SDK-AUTH-FR-008.

Acceptance criteria:

- `SS-IAM-FR-065-AC1`: An administrator disables a customer account; sign-in is refused (VE-003) and one IdentityDisabled event is published.

### SS-IAM-FR-070 Identity logs

Priority: Must. Type: Functional. SRS page 29. Architecture reference: LOG-7.3.2.1; PHY-18.10; DEV-001

> Sign-in, audit, provisioning and risk logs of the External ID tenants shall be streamed to the platform Log Analytics workspace and kept per the retention taxonomy (values owned by ADAFSA). Workforce sign-in and audit logs of the UDP applications shall be exported by DGE to the same workspace.

Acceptance criteria:

- `SS-IAM-FR-070-AC1`: Sign-in logs of both tenants are queryable in Log Analytics within 15 minutes.

### SS-IAM-FR-071 Telemetry of integration components

Priority: Must. Type: Functional. SRS page 29. Architecture reference: COM-LOG-001; COM-TRACE-001

> The IAM integration components shall log through the Logging SDK and emit telemetry through the APM SDK.

Acceptance criteria:

- `SS-IAM-FR-071-AC1`: Each Identity Integration API request has a trace and structured log records with the same correlation ID.

### SS-IAM-FR-072 Identity alerts

Priority: Must. Type: Functional. SRS page 29. Architecture reference: OMH V2.0; Architect's decision

> Alerts shall be raised for privileged role activation, emergency account use, risky sign-ins, UAE PASS federation failures and a rise in failed sign-ins.

Details:

- Thresholds are settings set through the OMH SLO process.

Acceptance criteria:

- `SS-IAM-FR-072-AC1`: A simulated UAE PASS outage raises the federation alert.

### SS-IAM-FR-080 Web portals through the BFF

Priority: Must. Type: Functional. SRS page 29. Architecture reference: PHY-18.8; Architect's decision

> Web portals shall be registered as confidential clients through their BFF. Tokens shall be kept on the server side; the browser holds only a secure, HTTP-only, same-site session cookie.

Acceptance criteria:

- `SS-IAM-FR-080-AC1`: No access token is readable from browser storage.

### SS-IAM-FR-081 Mobile apps

Priority: Must. Type: Functional. SRS page 29. Architecture reference: PHY-18.8

> Mobile apps shall be registered as public clients using authorization code with PKCE through the system browser, keeping tokens in the secure storage of the operating system.

Acceptance criteria:

- `SS-IAM-FR-081-AC1`: The mobile app signs in without an embedded web view.

### SS-IAM-FR-082 Validation at entry and boundary

Priority: Must. Type: Functional. SRS page 30. Architecture reference: LOG-7.2.1; LOG-7.2.2; COM-AUTHZ-002

> API Management shall validate IAM tokens at the platform entry and the External / Gov gateway; services validate again through the Auth SDK.

Acceptance criteria:

- `SS-IAM-FR-082-AC1`: A call that bypasses API Management is still rejected by the service without a valid token (SDK-AUTH-FR-023).

### SS-IAM-NFR-001 Availability

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: PHY-14; PHY-5.5-10/12

> Identity platform availability follows the Microsoft service level for the licensed tiers. The integration components shall run at least two instances across availability zones in UAE North, with a standby deployment in UAE Central.

### SS-IAM-NFR-002 Availability

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: Architect's decision

> Sign-in shall not depend on the claims enrichment endpoint unless a required claim needs it; if used, its availability target equals that of sign-in.

### SS-IAM-NFR-003 Performance

Priority: Should. Type: Non-functional. SRS page 30. Architecture reference: Architect's decision

> Identity Integration API: 95th percentile response time of 200 ms or less under baseline load (default target).

### SS-IAM-NFR-004 Scalability

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: PHY-15.1

> The customer pool shall be sized for the expected number of registered and monthly active users, which ADAFSA provides.

### SS-IAM-NFR-005 Portability

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: PHY-5.5-06/07; CONF-004

> Consumers shall depend only on OpenID Connect, OAuth 2.0, SAML 2.0 and the UDP principal. Replacing the IAM product shall affect only the IAM module and its integration.

### SS-IAM-NFR-006 Data residency

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: PHY-5.5; PHY-18.9; ADR-IAM-05

> Identity data at rest shall be stored in the UAE. External ID tenants shall be created with the UAE as data location. Workforce identity data shall be held under the government data residency arrangement of the DGE tenant, confirmed in writing by DGE. Data minimisation applies (SEC-004). Written data-location confirmation from Microsoft and DGE is required before production go-live (Dependency 9).

### SS-IAM-NFR-007 Localization

Priority: Must. Type: Non-functional. SRS page 30. Architecture reference: LOG-7.3.2.1

> Customer sign-in, sign-up and error pages shall be available in Arabic (right to left) and English with ADAFSA branding.

### SS-IAM-SEC-001 Security

Priority: Must. Type: Security. SRS page 30. Architecture reference: PHY-18.8

> MFA shall be required for all workforce users and for customers where the operation requires it; phishing-resistant MFA for privileged roles. Legacy authentication protocols shall be blocked. In the workforce tenant, DGE applies these controls to the UDP applications.

### SS-IAM-SEC-002 Security

Priority: Must. Type: Security. SRS page 31. Architecture reference: PHY-12.2

> Conditional Access shall enforce baseline policies: MFA, location and risk based rules, blocked legacy authentication, session controls for administrators. UDP owns these policies in the External ID tenants; DGE applies them to the UDP applications in the workforce tenant.

### SS-IAM-SEC-003 Security

Priority: Must. Type: Security. SRS page 31. Architecture reference: PHY-18.8 (credential protection)

> Passwords, where local accounts exist, shall be held only by the identity platform in hashed form and never exposed in logs, errors or telemetry.

### SS-IAM-SEC-004 Security

Priority: Must. Type: Security. SRS page 31. Architecture reference: PHY-18.9

> Identity attributes shall be classified (Internal / Confidential / Sensitive). National ID numbers are Sensitive and shall not be persisted in IAM beyond what federation requires; Customer MDM is the system of record. IAM keeps only the attributes of the UDP principal and the sign-in names.

### SS-IAM-SEC-005 Security

Priority: Must. Type: Security. SRS page 31. Architecture reference: PHY-17.1; Architect's decision

> Configuration of the External ID tenants (application registrations, roles, Conditional Access, user flows) shall be managed as code through Azure DevOps with review and approval, and drift shall be detected. Workforce tenant objects for UDP shall be requested from DGE through a versioned request pack kept in Git.

### SS-IAM-SEC-006 Security

Priority: Must. Type: Security. SRS page 31. Architecture reference: COM-AUTHZ-003

> Least privilege: every application and workload receives only the scopes and roles it needs; administrative consent is controlled by IAM administrators.

### SS-IAM-OBS-001 Observability

Priority: Must. Type: Observability. SRS page 31. Architecture reference: OMH V2.0

> Identity health dashboard: sign-in success and failure rates per pool and provider, MFA failures, federation errors and latency of the integration components.

### SS-IAM-OBS-002 Observability

Priority: Should. Type: Observability. SRS page 31. Architecture reference: OMH V2.0

> Golden signals and SLOs of the integration components shall follow the OMH SLO method; targets are owned by ADAFSA.

## Part B: Auth SDK

### SDK-AUTH-FR-001 Validate every access token

Priority: Must. Type: Functional. SRS page 33. Architecture reference: PHY-18.8-04/05/10; LOG-7.3.2.1-03; COM-AUTHN-001

> The SDK shall validate the bearer access token of every request to a protected endpoint: signature, issuer, audience, expiry and not-before with a configurable clock skew, and the signing algorithm against an allow-list.

Details:

- Unsigned tokens and the 'none' algorithm are rejected.
- Validation is performed by Microsoft.Identity.Web on ASP.NET Core JwtBearer (DR-01); the SDK configures it and adds no own parsing or cryptography (SEC-001).

Acceptance criteria:

- `SDK-AUTH-FR-001-AC1`: A token with a changed payload, a wrong issuer, a wrong audience or an expired lifetime beyond the skew is rejected with 401.

### SDK-AUTH-FR-002 Signing key discovery and rollover

Priority: Must. Type: Functional. SRS page 33. Architecture reference: PHY-18.8-10; SS-IAM-FR-014

> The SDK shall discover signing keys from the OpenID Connect metadata of each trusted issuer, cache them, and refresh them on a schedule and on an unknown key identifier (rate limited), so that key rollover needs no restart.

Details:

- Key states and health effects are shown in Figure 8.

Acceptance criteria:

- `SDK-AUTH-FR-002-AC1`: After the issuer rolls its key, tokens signed with the new key are accepted without a restart.

### SDK-AUTH-FR-003 Several trusted issuers

Priority: Must. Type: Functional. SRS page 33. Architecture reference: PHY-7.1.1-07; PHY-12.2-01; SS-IAM-FR-010

> The SDK shall support several trusted issuers at the same time, each defined in configuration with its metadata address, accepted audiences, identity pool and claims mapping profile. Tokens from any other issuer shall be rejected.

Details:

- Typical set: the workforce tenant (Entra ID) and the customer tenant (Entra External ID) of the environment.
- Issuers are settings (Auth.Issuers), not code.

Acceptance criteria:

- `SDK-AUTH-FR-003-AC1`: A token from an issuer not listed in Auth.Issuers is rejected with 401.

### SDK-AUTH-FR-004 Access tokens only

Priority: Must. Type: Functional. SRS page 33. Architecture reference: PHY-18.8-05; LOG-7.3.2.1-03

> The SDK shall accept only access tokens. ID tokens, refresh tokens and tokens issued for another audience shall be rejected.

Acceptance criteria:

- `SDK-AUTH-FR-004-AC1`: An ID token presented as bearer token is rejected with 401.

### SDK-AUTH-FR-005 Protected by default

Priority: Must. Type: Functional. SRS page 34. Architecture reference: COM-AUTHN-001; COM-AUTHZ-002; LOG-7.2.1-06; PRI-D4-04; ADR-IAM-10

> Endpoints shall be protected by default. Public read access shall need an explicit PublicRead marker on the endpoint: the endpoint is read-only, the caller presents a valid channel client token with no end-user, and only the declared public projection is returned. The SDK shall list every PublicRead endpoint at start-up in the service log for review.

Details:

- PublicRead is the generic form of the explicit anonymous marker; no endpoint accepts a call without a token. API Management validates the channel client token at the platform entry (SS-IAM-FR-082).
- PublicRead on a write operation fails at start-up.

Acceptance criteria:

- `SDK-AUTH-FR-005-AC1`: An endpoint without any marker rejects a call without a user token; a PublicRead endpoint rejects a call without a channel client token with 401; the start-up log lists every PublicRead endpoint.

### SDK-AUTH-FR-006 One-line registration

Priority: Must. Type: Functional. SRS page 34. Architecture reference: COM-AUTHN-001; Architect's decision

> The SDK shall be added to an ASP.NET Core service with one registration call for services and one for middleware, consistent with the other UDP SDKs.

Acceptance criteria:

- `SDK-AUTH-FR-006-AC1`: A new service is protected with AddUdpAuth and UseUdpAuth only.

### SDK-AUTH-FR-007 Environment issuer guard

Priority: Must. Type: Functional. SRS page 34. Architecture reference: PHY-12.2-01; SS-IAM-FR-008

> The SDK shall hold the trusted issuer set per environment and shall refuse to start when an issuer marked non-production (DEV or TEST) is configured in UAT, PROD or DR.

Details:

- Complements SEC-003 for the test issuer.

Acceptance criteria:

- `SDK-AUTH-FR-007-AC1`: A PROD service configured with the non-production External ID tenant fails at start-up with a clear configuration error.

### SDK-AUTH-FR-008 Reject tokens issued before a revocation event

Priority: Must. Type: Functional. SRS page 34. Architecture reference: LOG-7.3.2.1; SS-IAM-FR-021, 062, 065; ADR-IAM-08

> The SDK shall consume RoleAssignmentChanged and IdentityDisabled events through the Messaging SDK and reject with 401 any token of that subject issued before the event, so that the BFF obtains a new token and a role change or a disabled account takes effect in every service within 5 minutes.

Details:

- The SDK keeps the latest revocation time per subject in process and through the Caching SDK, for the access token lifetime (60 minutes), and compares it with the iat claim. No call to IAM is made per request.
- If events lag by more than Auth.Revocation.MaxLagSeconds (default 300), the SDK reports health as degraded and an alert is raised.
- Setting Auth.Revocation.Enabled (default true).

Acceptance criteria:

- `SDK-AUTH-FR-008-AC1`: After a role removal, a token issued before the change is rejected with 401 in every service within 5 minutes, and a new token carries the new roles.

### SDK-AUTH-FR-010 Map to the UDP principal

Priority: Must. Type: Functional. SRS page 35. Architecture reference: PHY-5.5-06/07; CONF-004

> The SDK shall map each validated token to the UDP principal (chapter Data Requirements) using the claims mapping profile of its issuer. Service code shall use only the UDP principal and shall not read provider-specific claims.

Details:

- This keeps services independent of the IAM product (CONF-004, NFR-007).

Acceptance criteria:

- `SDK-AUTH-FR-010-AC1`: A code scan of a reference service finds no reads of provider claims (oid, tid, scp, roles) outside the SDK.

### SDK-AUTH-FR-011 Principal accessor

Priority: Must. Type: Functional. SRS page 35. Architecture reference: Architect's decision

> The SDK shall expose the current principal through an injectable accessor that works in HTTP requests and in background processing started by a request.

Acceptance criteria:

- `SDK-AUTH-FR-011-AC1`: A background task started by a request reads the same SubjectId as the request.

### SDK-AUTH-FR-012 Principal type

Priority: Must. Type: Functional. SRS page 35. Architecture reference: PHY-12.2-05; PHY-12.3-03/04; SS-IAM-FR-005/006

> The UDP principal shall state the principal type: User, Service (UDP workload) or ExternalSystem (registered external client).

Details:

- External systems, including partner and government systems, are clients, not an identity pool.

Acceptance criteria:

- `SDK-AUTH-FR-012-AC1`: A client-credential token of a UDP workload yields Service; one of a registered external client yields ExternalSystem.

### SDK-AUTH-FR-013 Stable identity key

Priority: Must. Type: Functional. SRS page 36. Architecture reference: PHY-12.2-01; SS-IAM-FR-063

> Identity and authorization decisions shall use the immutable subject identifier qualified by its issuer. E-mail address, user principal name, phone number and display name shall not be used as identity keys.

Acceptance criteria:

- `SDK-AUTH-FR-013-AC1`: Changing a user's e-mail address does not change SubjectId.

### SDK-AUTH-FR-014 Identity tenant

Priority: Must. Type: Functional. SRS page 36. Architecture reference: PHY-12.2-01/04; SS-IAM-FR-008

> The UDP principal shall carry the identity tenant identifier of the issuer (Entra tid) as a separate field.

Details:

- Identifies the directory, not a business tenant (FR-016).

Acceptance criteria:

- `SDK-AUTH-FR-014-AC1`: Workforce and customer principals carry different IdentityTenantId values.

### SDK-AUTH-FR-015 Asserted end-user from TAMM

Priority: Must. Type: Functional. SRS page 36. Architecture reference: LOG-7.2.2-02; PHY-12.2-05; SS-IAM-FR-041

> For calls from a registered TAMM client, the SDK shall expose an end-user asserted by that client separately from the authenticated caller, and only when the client is configured as trusted for assertion. The asserted user shall carry the TAMM verification level and login method, mapped to AssuranceLevel (Verified, or Basic when Non-Verified or absent).

Details:

- The authenticated caller stays the ExternalSystem principal; the asserted user is never treated as a UDP user token.
- Trust per client is a setting (Auth.AssertedUser.TrustedClients); default empty, so the feature is off.
- A client is added to the trusted list only after the ADAFSA-TAMM trust agreement (Dependency 13).

Acceptance criteria:

- `SDK-AUTH-FR-015-AC1`: An assertion from a client not in the trusted list is rejected with 403 (VE-014).

### SDK-AUTH-FR-016 No business tenant from tokens

Priority: Must. Type: Functional. SRS page 36. Architecture reference: Architect's decision

> The principal shall expose the identity tenant only. A business tenant (for example an establishment or emirate scope) shall not be derived from token claims; services obtain it from their own data or the delegation context.

Details:

- The Rule Decision Engine tenant scope (SS-RUL-FR-030) is supplied by the calling service.

Acceptance criteria:

- `SDK-AUTH-FR-016-AC1`: The principal has no business-tenant field.

### SDK-AUTH-FR-017 Organizational unit

Priority: Must. Type: Functional. SRS page 37. Architecture reference: SS-IAM-FR-024; Content Sphere CMS SRS SS-UCMS-FR-032/033

> The UDP principal shall expose the organizational-unit identifier of a workforce user (OrgUnitId) from the orgUnit claim, so consumers do not read the claim directly.

Details:

- Ancestor expansion is done by the consumer through the Identity Integration API or its own cache (SS-IAM-FR-055).

Acceptance criteria:

- `SDK-AUTH-FR-017-AC1`: A staff principal exposes OrgUnitId; a customer principal has none.

### SDK-AUTH-FR-020 Permission-based policies

Priority: Must. Type: Functional. SRS page 37. Architecture reference: COM-AUTHZ-003; PHY-12.2-03/06; LOG-7.2.1-06

> The SDK shall provide policy-based authorization: a service declares named permissions in code and maps each one to requirements; endpoints reference permissions, not raw roles.

Details:

- The permission catalogue of each service is defined per wave (Out of Scope).

Acceptance criteria:

- `SDK-AUTH-FR-020-AC1`: An endpoint marked with a permission rejects a caller whose principal does not meet the mapped requirements with 403.

### SDK-AUTH-FR-021 Standard requirement types

Priority: Must. Type: Functional. SRS page 37. Architecture reference: PHY-18.8-06/07; LOG-7.3.2.1-02; SS-IAM-FR-016

> The SDK shall provide these standard requirement types: required scope, required role, required application role (for Service and ExternalSystem callers), required principal type, minimum assurance level, required delegation context and privileged access (FR-025).

Details:

- The minimum assurance level per permission is a setting (Auth.Assurance.MinimumByPermission); values are set per wave.
- UAE PASS levels are mapped to AssuranceLevel by the claims mapping profile (SS-IAM-FR-016).

Acceptance criteria:

- `SDK-AUTH-FR-021-AC1`: A UAE PASS user below the configured minimum assurance receives the step-up response (SDK-AUTH-FR-028).

### SDK-AUTH-FR-022 Resource-level extension point

Priority: Must. Type: Functional. SRS page 37. Architecture reference: LOG-7.3.3; COM-AUTHZ-003

> The SDK shall provide a resource-level authorization extension point (for example ownership or organizational scope checks). The SDK shall contain no business rules; the logic belongs to the service.

Acceptance criteria:

- `SDK-AUTH-FR-022-AC1`: A service registers a resource handler and receives the principal and the resource.

### SDK-AUTH-FR-023 Enforce at the boundary

Priority: Must. Type: Functional. SRS page 38. Architecture reference: COM-AUTHZ-002; PHY-12.2-06; PHY-18.8-05; SS-IAM-FR-082

> Authorization shall be enforced in the service whether or not API Management or the channel already checked it. UI checks shall not replace it.

Acceptance criteria:

- `SDK-AUTH-FR-023-AC1`: Calling the service directly in the cluster, bypassing APIM, gives the same 401 / 403 result.

### SDK-AUTH-FR-024 No trust from network location

Priority: Must. Type: Functional. SRS page 38. Architecture reference: COM-SEC-001; PHY-12.3-07/08; PRI-D4-06

> Internal service-to-service requests shall be authenticated and authorized like external ones. Network location shall grant no trust.

Details:

- A token is required even when a service mesh adds mTLS (CONF-002).

Acceptance criteria:

- `SDK-AUTH-FR-024-AC1`: An internal call without a token is rejected with 401.

### SDK-AUTH-FR-025 Privileged access

Priority: Must. Type: Functional. SRS page 38. Architecture reference: PHY-12.2-07; SS-IAM-FR-030

> The SDK shall provide a privileged requirement type that combines an administrative role with a minimum assurance level, for administrative operations.

Details:

- Admin roles per module are defined per wave; activation is managed in IAM (SS-IAM-FR-030).

Acceptance criteria:

- `SDK-AUTH-FR-025-AC1`: An admin operation called with the admin role but without the required assurance is rejected with 403.

### SDK-AUTH-FR-026 Never trust identity headers

Priority: Must. Type: Functional. SRS page 38. Architecture reference: COM-AUTHZ-001; PHY-18.8-05

> The SDK shall build the principal only from the validated token and verified delegation. Identity, role or tenant headers set by API Management, a BFF or any caller shall be ignored.

Acceptance criteria:

- `SDK-AUTH-FR-026-AC1`: A request carrying an X-User-Id header with another user's ID is processed as the token's subject only.

### SDK-AUTH-FR-027 Access decisions in-process

Priority: Must. Type: Functional. SRS page 38. Architecture reference: Rule Decision Engine Service SRS (business decisions only); DR-02

> Access decisions shall be evaluated in-process by ASP.NET Core authorization policies inside the SDK. The Rule Decision Engine shall be used only for business decisions, never for access control.

Details:

- DR-02. Avoids a network hop and a dependency on every request.

Acceptance criteria:

- `SDK-AUTH-FR-027-AC1`: With the Rule Decision Engine unavailable, authentication and authorization still complete.

### SDK-AUTH-FR-028 Step-up for insufficient assurance

Priority: Must. Type: Functional. SRS page 39. Architecture reference: LOG-7.3.2.1-02; RFC 9470; SS-IAM-FR-016

> When a User principal is below the minimum assurance level of the requested permission, the SDK shall return HTTP 401 with a WWW-Authenticate Bearer header carrying error "insufficient_user_authentication" and the required acr values (RFC 9470), and error code AUTH_STEP_UP_REQUIRED.

Details:

- The BFF starts a new authorization request with the required acr values. If the user cannot reach the level, the channel shows a generic upgrade message.
- Service and ExternalSystem callers below a minimum still receive 403 (FR-051).
- Minimum levels come from Auth.Assurance.MinimumByPermission (FR-021).

Acceptance criteria:

- `SDK-AUTH-FR-028-AC1`: A Basic user calling a permission that needs Verified receives 401 with error insufficient_user_authentication and acr_values Verified.

### SDK-AUTH-FR-030 Workload identity for own calls

Priority: Must. Type: Functional. SRS page 39. Architecture reference: COM-SEC-001; COM-KV-001; PHY-12.3-03/04; SS-IAM-FR-006

> The SDK shall acquire tokens for calls made by the service itself through the OAuth 2.0 client credentials flow using AKS Workload Identity federation. Client secrets shall not be used. Tokens shall be cached until shortly before expiry.

Details:

- Acquisition and caching use MSAL (DR-01); outbound tokens stay in process (FR-046).

Acceptance criteria:

- `SDK-AUTH-FR-030-AC1`: A service with no secret in configuration obtains a token for a downstream API.

### SDK-AUTH-FR-031 One workload credential

Priority: Should. Type: Functional. SRS page 39. Architecture reference: PHY-12.3-03; COM-SEC-001

> The SDK shall provide the same workload identity credential to the other SDKs and Azure clients (Messaging, Caching, Storage, Key Vault), so a service has one identity configuration.

Acceptance criteria:

- `SDK-AUTH-FR-031-AC1`: The Messaging SDK authenticates to Service Bus with the credential supplied by the Auth SDK.

### SDK-AUTH-FR-032 Outbound handler per client

Priority: Must. Type: Functional. SRS page 40. Architecture reference: PHY-18.8-06; LOG-7.3.2.1-03; SS-IAM-FR-011/012

> The SDK shall provide an outbound HTTP handler that attaches the right token per named downstream client: workload token, on-behalf-of token for the downstream audience (default in user context) or forwarded user token (only by approved setting, for calls inside one service boundary). The mode shall be set in configuration per client.

Acceptance criteria:

- `SDK-AUTH-FR-032-AC1`: A user-context client with no mode set attaches an on-behalf-of token for the downstream audience; Forward applies only when set explicitly.

### SDK-AUTH-FR-033 Propagate trace context

Priority: Must. Type: Functional. SRS page 40. Architecture reference: COM-TRACE-001

> The outbound handler shall propagate the W3C trace context and correlation identifier with the call.

Acceptance criteria:

- `SDK-AUTH-FR-033-AC1`: The downstream span shares the trace ID of the caller.

### SDK-AUTH-FR-034 No user tokens outside UDP

Priority: Must. Type: Functional. SRS page 40. Architecture reference: PHY-12.2-05; Architect's decision

> User tokens shall never be forwarded to systems outside the UDP platform. Calls to external systems shall use the credentials registered for that integration.

Acceptance criteria:

- `SDK-AUTH-FR-034-AC1`: Configuring Forward mode for a client marked External fails at start-up.

### SDK-AUTH-FR-035 Resilient dependency calls

Priority: Must. Type: Functional. SRS page 40. Architecture reference: COM-RES-001; COM-AUTHN-004; PHY-14.3-01

> Calls to issuer metadata, token endpoints and the delegation resolver shall use the centrally configured timeouts, bounded retries with backoff and circuit breakers.

Acceptance criteria:

- `SDK-AUTH-FR-035-AC1`: With the delegation resolver timing out, the circuit opens and requests fail fast with 503 (SDK-AUTH-VE-008).

### SDK-AUTH-FR-036 User information only via IAM APIs

Priority: Must. Type: Functional. SRS page 40. Architecture reference: LOG-7.3.2.1-04; SS-IAM-FR-050/052

> The SDK shall not call Microsoft Graph. Where a service needs profile data beyond the principal, it shall use the Identity Integration API.

Acceptance criteria:

- `SDK-AUTH-FR-036-AC1`: The SDK package has no dependency on Microsoft Graph.

### SDK-AUTH-FR-040 Verify acting-for context

Priority: Must. Type: Functional. SRS page 41. Architecture reference: LOG-7.3.2.1-05; LOG-6.3.3-01; PHY-8.2.2-11; PRI-D4-04; SS-IAM-FR-040

> The SDK shall accept an acting-for context sent with a request (organization or person on whose behalf the user acts; header name set by Auth.Delegation.HeaderName) and shall verify it through a pluggable delegation resolver backed by the Empowerment & Delegation Service, which returns only approved, active grants. Unverified context shall be rejected.

Details:

- The resolver contract follows Assumption 6 and is fixed by the Delegation service SRS (Dependency 3).

Acceptance criteria:

- `SDK-AUTH-FR-040-AC1`: A request acting for an establishment the user is not empowered for is rejected with 403 AUTH_DELEGATION_DENIED.

### SDK-AUTH-FR-041 Cache positive delegation decisions

Priority: Should. Type: Functional. SRS page 41. Architecture reference: LOG-9.4-02; Caching SDK V2

> Positive delegation decisions may be cached through the Caching SDK for a short configurable time. Negative decisions shall not be cached. A DelegationRevoked event shall evict the cached grant.

Details:

- Default Auth.Delegation.CacheSeconds = 60.

Acceptance criteria:

- `SDK-AUTH-FR-041-AC1`: After a revocation event, the next request is checked against the resolver.

### SDK-AUTH-FR-042 Actor and represented party

Priority: Must. Type: Functional. SRS page 41. Architecture reference: LOG-7.3.2.1-05; SDK-AUD-FR-004

> The UDP principal shall expose both the acting user (Actor) and the represented party (OnBehalfOf), and both shall be available to logging and the Audit Trail SDK.

Details:

- The principal also exposes CustomerContext: Individual, or Company when a verified acting-for context of type Establishment exists. It is derived per request and is never a token claim (FR-016; SS-IAM-FR-040).

Acceptance criteria:

- `SDK-AUTH-FR-042-AC1`: A delegated request produces logs and audit events that show both identities.

### SDK-AUTH-FR-043 Actor context for the Audit Trail SDK

Priority: Must. Type: Functional. SRS page 41. Architecture reference: SDK-AUD-FR-004; CON-8.9-05

> The SDK shall provide the actor context consumed by the Audit Trail SDK: actor identifier from SubjectId, actor type from principal type and identity pool (Customer pool user: Customer; Workforce pool user: Employee; Service: System; ExternalSystem: Integration), display name, and the on-behalf-of party from the verified delegation. Audit events shall not read token claims directly.

Acceptance criteria:

- `SDK-AUTH-FR-043-AC1`: A delegated approval produces an audit event with actor, actor type and on-behalf-of filled from the principal.

### SDK-AUTH-FR-044 Delegation scope covers the permission

Priority: Must. Type: Functional. SRS page 42. Architecture reference: LOG-7.3.2.1-05; Architect's decision

> The SDK shall pass the requested permission to the delegation resolver and allow the request only when the delegation grant covers that permission.

Details:

- Permission codes covered by a delegation are configured per wave.

Acceptance criteria:

- `SDK-AUTH-FR-044-AC1`: A delegate allowed to view but not to submit is rejected with 403 on submit.

### SDK-AUTH-FR-045 Actor context for message consumers

Priority: Must. Type: Functional. SRS page 42. Architecture reference: SDK-AUD-FR-004; COM-TRACE-001; PHY-18.9

> In a message consumer, the SDK shall build the actor and on-behalf-of context from the Messaging SDK envelope, so that the Audit Trail SDK works the same way as in a request. Messages shall never carry tokens.

Details:

- The producing service puts the identifiers in the envelope through the Messaging SDK.

Acceptance criteria:

- `SDK-AUTH-FR-045-AC1`: An audit event raised in a consumer carries the actor of the originating request.

### SDK-AUTH-FR-046 What is cached where

Priority: Must. Type: Functional. SRS page 42. Architecture reference: LOG-9.4-02; Caching SDK V2; COM-LOG-004

> Delegation grants shall be cached only through the Caching SDK. Signing keys and outbound tokens shall be cached in process by the Microsoft libraries and shall not be written to a shared cache.

Acceptance criteria:

- `SDK-AUTH-FR-046-AC1`: No token or key appears in the shared cache.

### SDK-AUTH-FR-050 Generic 401

Priority: Must. Type: Functional. SRS page 42. Architecture reference: COM-AUTHN-002; COM-AUTHN-003; COM-LOG-003

> A missing, invalid or expired token shall return HTTP 401 with a WWW-Authenticate Bearer header and the common error envelope with error code AUTH_UNAUTHENTICATED and a correlation ID. The response shall not reveal which check failed.

Acceptance criteria:

- `SDK-AUTH-FR-050-AC1`: Expired and forged tokens return identical 401 bodies apart from the correlation ID.

### SDK-AUTH-FR-051 Generic 403

Priority: Must. Type: Functional. SRS page 43. Architecture reference: COM-SEC-002; COM-AUTHN-003; COM-LOG-003

> An authenticated caller without the required permission shall receive HTTP 403 with the common error envelope (AUTH_FORBIDDEN, or AUTH_DELEGATION_DENIED for delegation). The response shall not reveal the policy or the missing permission.

Acceptance criteria:

- `SDK-AUTH-FR-051-AC1`: The 403 body contains no permission or role name.

### SDK-AUTH-FR-052 Fail closed with 503

Priority: Must. Type: Functional. SRS page 43. Architecture reference: COM-AUTHN-004; PHY-14.2-02

> When validation cannot be completed because issuer metadata or the delegation resolver is unavailable, the SDK shall fail closed and return HTTP 503 with AUTH_DEPENDENCY_UNAVAILABLE, distinct from 401 and 403.

Acceptance criteria:

- `SDK-AUTH-FR-052-AC1`: With no valid cached keys and the issuer unreachable, requests receive 503, never 200.

### SDK-AUTH-FR-060 Security log events

Priority: Must. Type: Functional. SRS page 43. Architecture reference: COM-LOG-001; COM-LOG-002; PHY-18.8-09

> The SDK shall log authentication failures (reason category), authorization denials (permission name, subject identifier, client, correlation ID) and key refresh events through the Logging SDK.

Acceptance criteria:

- `SDK-AUTH-FR-060-AC1`: Each 401 and 403 has one structured log record with the same correlation ID.

### SDK-AUTH-FR-061 Metrics

Priority: Must. Type: Functional. SRS page 43. Architecture reference: PHY-18.6-01; PHY-10.2-05; COM-TRACE-001

> The SDK shall emit metrics through the APM SDK: validations and failures by reason, authorization denials by permission, key refreshes, outbound token acquisitions, latencies and delegation resolver calls.

Acceptance criteria:

- `SDK-AUTH-FR-061-AC1`: The metrics are visible in Azure Monitor for a reference service.

### SDK-AUTH-FR-062 Health contribution

Priority: Should. Type: Functional. SRS page 43. Architecture reference: PHY-14.3-01; Architect's decision

> The SDK shall contribute to the service health check: degraded when issuer metadata is unreachable but cached keys are valid; unhealthy when no valid keys are available.

Acceptance criteria:

- `SDK-AUTH-FR-062-AC1`: Blocking the metadata address turns health to degraded, then unhealthy after Auth.Keys.MaxCacheHours.

### SDK-AUTH-FR-070 Test kit

Priority: Must. Type: Functional. SRS page 44. Architecture reference: Architect's decision

> The SDK shall provide a test kit with a test token issuer and principal builders for unit and integration tests, so tests cover authorization paths without real IAM accounts.

Acceptance criteria:

- `SDK-AUTH-FR-070-AC1`: A unit test issues a token for any principal type and permission set.

### SDK-AUTH-NFR-001 Performance

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: Architect's decision

> Token validation and principal mapping shall add no more than Auth.Performance.P95Ms (default 2 ms) at the 95th percentile per request, excluding the first key download; confirmed in performance tests.

### SDK-AUTH-NFR-002 Performance

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: Architect's decision

> Outbound tokens shall be served from cache; no request shall trigger a token call unless the cached token is missing or near expiry.

### SDK-AUTH-NFR-003 Availability

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: PHY-14.3-01; COM-AUTHN-004

> When issuer metadata is unreachable, validation shall continue with cached keys until Auth.Keys.MaxCacheHours (default 24), then fail closed.

### SDK-AUTH-NFR-004 Reliability

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: Architect's decision

> The SDK shall be thread-safe and shall not block request threads on network calls.

### SDK-AUTH-NFR-005 Compatibility

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: PHY-7.1.1; COM-VER-002; ADR-IAM-11

> The SDK shall target the .NET 10 LTS runtime and support ASP.NET Core minimal APIs and controllers.

### SDK-AUTH-NFR-006 Maintainability

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: COM-VER-002/005/006; PHY-17.1-02

> The SDK shall follow semantic versioning and the deprecation and transition rules of the Common SRS, and shall be published to the internal Azure Artifacts feed.

### SDK-AUTH-NFR-007 Portability

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: PHY-5.5-06/07; CONF-004; SS-IAM-NFR-005

> Replacing the IAM product with another OpenID Connect provider issuing JWT access tokens shall need only configuration changes (issuers, audiences, claims mapping profile), proven by conformance tests against a second issuer.

### SDK-AUTH-NFR-008 Usability

Priority: Should. Type: Non-functional. SRS page 44. Architecture reference: Architect's decision

> A developer shall be able to protect a new service by following the developer guide, without IAM-specific knowledge.

### SDK-AUTH-NFR-009 Disaster recovery

Priority: Must. Type: Non-functional. SRS page 44. Architecture reference: PHY-5.5-10/12; PHY-14-01; PHY-9.1-04

> The SDK shall have no regional dependency of its own: in DR (UAE Central) it uses the same issuers as PROD and reads its settings from the configuration replica.

### SDK-AUTH-SEC-001 Security

Priority: Must. Type: Security. SRS page 44. Architecture reference: COM-AUTHN-005; LOG-7.3.2.1-07; PHY-18.8-02

> The SDK shall use maintained Microsoft libraries (Microsoft.Identity.Web, Microsoft.IdentityModel, MSAL) for token parsing, signature validation and token acquisition, and shall not implement its own cryptography, token parsing or token issuing.

### SDK-AUTH-SEC-002 Security

Priority: Must. Type: Security. SRS page 45. Architecture reference: COM-LOG-004; PHY-18.9

> Tokens, secrets, credentials and claims classified Sensitive shall never appear in logs, traces, metric labels, exceptions or error responses. Token identifiers may be logged only as a hash.

### SDK-AUTH-SEC-003 Security

Priority: Must. Type: Security. SRS page 45. Architecture reference: Architect's decision

> The test issuer shall be impossible to activate in UAT, PROD and DR: the service shall refuse to start if test issuer configuration is present in those environments.

### SDK-AUTH-SEC-004 Security

Priority: Must. Type: Security. SRS page 45. Architecture reference: COM-SEC-001; PHY-18.8-10

> Issuer metadata shall be retrieved over HTTPS only, through the controlled outbound path of the platform.

### SDK-AUTH-SEC-005 Security

Priority: Must. Type: Security. SRS page 45. Architecture reference: PHY-17.1-02; Architect's decision

> SDK dependencies shall be scanned for known vulnerabilities in the build pipeline, and critical findings shall block release.

### SDK-AUTH-OBS-001 Observability

Priority: Must. Type: Observability. SRS page 45. Architecture reference: COM-TRACE-001; PHY-18.6-01

> Authentication and authorization steps shall appear as spans in the distributed trace of the request through the APM SDK.

### SDK-AUTH-OBS-002 Observability

Priority: Must. Type: Observability. SRS page 45. Architecture reference: COM-LOG-003; COM-TRACE-001

> The correlation ID returned in 401, 403 and 503 responses shall match the trace and log records of the request.

### SDK-AUTH-OBS-003 Observability

Priority: Should. Type: Observability. SRS page 45. Architecture reference: OMH V2.0; COM-LOG-001

> Alert rules shall exist for a rise in authentication failures, metadata refresh failures and delegation resolver failures; thresholds are settings set through the OMH SLO process.

## Validation and error rules (SRS chapter 13)

| ID | Page | If this happens | The component does this | Related |
|---|---|---|---|---|
| SS-IAM-VE-001 | 49 | UAE PASS unavailable or returns an error | Sign-in page shows a localized message with a retry option; alert raised; no fallback to a weaker method unless ADAFSA approves one. | SS-IAM-FR-003, SS-IAM-FR-072 |
| SS-IAM-VE-002 | 49 | User cancels or fails MFA | Sign-in stopped and logged; repeated failures trigger risk policies. | SS-IAM-SEC-001 |
| SS-IAM-VE-003 | 49 | Disabled or blocked account signs in | Sign-in refused with a generic message. | SS-IAM-FR-060 |
| SS-IAM-VE-004 | 49 | Client presents an expired or revoked certificate | Token request refused; alert to the integration owner. | SS-IAM-FR-005 |
| SS-IAM-VE-005 | 49 | Claims enrichment endpoint times out | Sign-in fails with a generic error (fail closed); alert raised. | SS-IAM-FR-017 |
| SS-IAM-VE-006 | 49 | Identity Integration API called by an unauthorized client | 403 in the common error envelope. | SS-IAM-FR-052, SS-IAM-FR-053 |
| SS-IAM-VE-007 | 49 | Configuration drift detected in a tenant | Alert to IAM administrators; pipeline state restored after review. | SS-IAM-SEC-005 |
| SS-IAM-VE-008 | 49 | Identity event cannot be published | Retried through the Messaging SDK outbox; sign-in is not blocked. | SS-IAM-FR-062 |
| SDK-AUTH-VE-001 | 49 | No Authorization header on a protected endpoint | 401 AUTH_UNAUTHENTICATED, WWW-Authenticate Bearer. | SDK-AUTH-FR-005, SDK-AUTH-FR-050 |
| SDK-AUTH-VE-002 | 49 | Token expired or not yet valid | 401; logged at information level, reason category 'lifetime'. | SDK-AUTH-FR-001, SDK-AUTH-FR-050 |
| SDK-AUTH-VE-003 | 49 | Invalid signature or unknown key after one metadata refresh | 401; logged at warning level; metric incremented. | SDK-AUTH-FR-001, SDK-AUTH-FR-002 |
| SDK-AUTH-VE-004 | 49 | Untrusted issuer, wrong audience or disallowed algorithm | 401; logged at warning level. | SDK-AUTH-FR-001, SDK-AUTH-FR-003 |
| SDK-AUTH-VE-005 | 49 | ID token or other non-access token presented | 401. | SDK-AUTH-FR-004 |
| SDK-AUTH-VE-006 | 49 | Valid token without the required permission | 403 AUTH_FORBIDDEN; denial logged with permission name and subject. | SDK-AUTH-FR-020, SDK-AUTH-FR-051 |
| SDK-AUTH-VE-007 | 49 | Acting-for context not confirmed or not covering the permission | 403 AUTH_DELEGATION_DENIED. | SDK-AUTH-FR-040, SDK-AUTH-FR-044 |
| SDK-AUTH-VE-008 | 49 | Delegation resolver unavailable or circuit open | 503 AUTH_DEPENDENCY_UNAVAILABLE; no fallback to access without delegation. | SDK-AUTH-FR-035, SDK-AUTH-FR-052 |
| SDK-AUTH-VE-009 | 49 | Issuer metadata unreachable, cached keys still valid | Request processed; health degraded; alert raised. | SDK-AUTH-FR-062, SDK-AUTH-NFR-003 |
| SDK-AUTH-VE-010 | 50 | Issuer metadata unreachable, no valid cached keys | 503 AUTH_DEPENDENCY_UNAVAILABLE; alert raised. | SDK-AUTH-FR-052 |
| SDK-AUTH-VE-011 | 50 | Outbound token acquisition fails | Typed exception to the service after bounded retries; no anonymous call is made. | SDK-AUTH-FR-030, SDK-AUTH-FR-035 |
| SDK-AUTH-VE-012 | 50 | Test issuer configured in UAT, PROD or DR | Service refuses to start. | SDK-AUTH-SEC-003 |
| SDK-AUTH-VE-013 | 50 | Non-production issuer configured in UAT, PROD or DR | Service refuses to start. | SDK-AUTH-FR-007 |
| SDK-AUTH-VE-014 | 50 | Asserted end-user from a client not trusted for assertion | 403 AUTH_FORBIDDEN; assertion ignored and logged. | SDK-AUTH-FR-015 |
| SDK-AUTH-VE-015 | 50 | User below the minimum assurance level of the permission | 401 AUTH_STEP_UP_REQUIRED with error insufficient_user_authentication and the required acr values. | SDK-AUTH-FR-021, SDK-AUTH-FR-028 |
| SDK-AUTH-VE-016 | 50 | Token issued before a RoleAssignmentChanged or IdentityDisabled event of its subject | 401 AUTH_UNAUTHENTICATED; the BFF obtains a new token. | SDK-AUTH-FR-008 |

## Use cases (SRS chapter 7)

| ID | Page | Consumer | Use case | Related requirements |
|---|---|---|---|---|
| SS-IAM-UC-001 | 15 | Citizen | Signs up and signs in to the public portal with UAE PASS and receives a UDP session. | SS-IAM-FR-002, SS-IAM-FR-003, SS-IAM-FR-011 |
| SS-IAM-UC-002 | 15 | Business representative | Signs in with UAE PASS and selects an establishment to act for; the delegation is verified per request. | SS-IAM-FR-003, SS-IAM-FR-040, SDK-AUTH-FR-040 |
| SS-IAM-UC-003 | 15 | Inspector | Signs in to the private mobile app with single sign-on and MFA and receives the roles and organizational unit of their group. | SS-IAM-FR-001, SS-IAM-FR-011, SS-IAM-FR-021, SS-IAM-FR-024 |
| SS-IAM-UC-004 | 15 | Administrator | Activates a privileged role for a limited time with approval to change production configuration. | SS-IAM-FR-030 |
| SS-IAM-UC-005 | 15 | External system | Obtains a token with a certificate and calls an API through the External / Gov gateway. | SS-IAM-FR-005, SS-IAM-FR-011 |
| SS-IAM-UC-006 | 15 | UDP service | Calls another service and Azure resources with its own workload identity. | SS-IAM-FR-006, SDK-AUTH-FR-030 |
| SS-IAM-UC-007 | 15 | Service team | Registers a new API resource with its scopes and application roles through the pipeline. | SS-IAM-FR-012, SS-IAM-FR-020 |
| SS-IAM-UC-008 | 15 | HR-driven leaver | An employee leaves; sign-in is blocked, roles are removed and events are published. | SS-IAM-FR-060, SS-IAM-FR-062 |
| SS-IAM-UC-009 | 15 | Customer MDM | Receives an IdentityRegistered event and links the identity to a customer record. | SS-IAM-FR-062, SS-IAM-FR-063 |
| SS-IAM-UC-010 | 15 | Non-.NET component | Validates a token locally with a maintained OpenID Connect library under the same rules. | SS-IAM-FR-051, SS-IAM-DEV-004 |
| SS-IAM-UC-011 | 15 | User without UAE PASS | Signs up through the alternative sign-in route at Basic assurance; the registration goes to officer review in the consuming service. | SS-IAM-FR-007, SS-IAM-FR-016 |
| SS-IAM-UC-012 | 15 | Legacy user | Signs in with UAE PASS, proves control of a legacy account with a one-time code and has it linked to the same Profile ID. | SS-IAM-FR-009, SS-IAM-FR-063 |
| SS-IAM-UC-013 | 15 | Administrator | Disables a customer account; sign-in is refused and IdentityDisabled is published. | SS-IAM-FR-062, SS-IAM-FR-065 |
| SS-IAM-UC-014 | 15 | Identity governance tool | Aggregates UDP accounts and roles and grants or removes a role; the new roles apply in the next token and older tokens are rejected within 5 minutes. | SS-IAM-FR-021, SS-IAM-FR-056, SDK-AUTH-FR-008 |
| SDK-AUTH-UC-001 | 15 | Developer | Protects an API endpoint with a declared permission; unauthenticated and unauthorized calls are rejected without extra code. | SDK-AUTH-FR-001, SDK-AUTH-FR-005, SDK-AUTH-FR-006, SDK-AUTH-FR-020 |
| SDK-AUTH-UC-002 | 15 | Customer via public BFF | A signed-in customer calls a service API; the service validates the token, builds the UDP principal and authorizes the call. | SDK-AUTH-FR-001, SDK-AUTH-FR-002, SDK-AUTH-FR-003, SDK-AUTH-FR-004, SDK-AUTH-FR-005, SDK-AUTH-FR-006, SDK-AUTH-FR-007, SDK-AUTH-FR-008, SDK-AUTH-FR-010, SDK-AUTH-FR-011, SDK-AUTH-FR-012, SDK-AUTH-FR-013, SDK-AUTH-FR-014, SDK-AUTH-FR-020, SDK-AUTH-FR-021 |
| SDK-AUTH-UC-003 | 15 | Business representative | A user acting on behalf of an establishment calls an API; the SDK verifies the delegation and its scope. | SDK-AUTH-FR-040, SDK-AUTH-FR-041, SDK-AUTH-FR-042, SDK-AUTH-FR-043, SDK-AUTH-FR-044 |
| SDK-AUTH-UC-004 | 15 | Background worker | A worker calls another service and Azure resources with its own workload identity, without secrets. | SDK-AUTH-FR-030, SDK-AUTH-FR-031, SDK-AUTH-FR-033 |
| SDK-AUTH-UC-005 | 15 | BFF or service | A service calls a downstream service in the user context with an on-behalf-of token for the downstream audience, or by forwarding the user token inside one service boundary when approved. | SDK-AUTH-FR-032, SDK-AUTH-FR-033, SDK-AUTH-FR-034 |
| SDK-AUTH-UC-006 | 16 | External system | An external system calls an API with a client-credential token; the SDK identifies it as ExternalSystem and applies application-role policies. | SDK-AUTH-FR-012, SDK-AUTH-FR-015, SDK-AUTH-FR-021 |
| SDK-AUTH-UC-007 | 16 | Platform | IAM rolls over its signing keys; services accept tokens signed with the new key without restart. | SDK-AUTH-FR-002, SS-IAM-FR-014 |
| SDK-AUTH-UC-008 | 16 | Platform | ADAFSA replaces the IAM product; services keep working after the issuer and claims mapping configuration is changed. | SDK-AUTH-FR-003, SDK-AUTH-FR-010, SDK-AUTH-NFR-007 |
| SDK-AUTH-UC-009 | 16 | QA | Automated tests issue test tokens for any principal and permission combination in DEV and TEST. | SDK-AUTH-FR-070 |
| SDK-AUTH-UC-010 | 16 | Message consumer | A consumer processes a message raised by a delegated request; audit events show the original actor and represented party. | SDK-AUTH-FR-043, SDK-AUTH-FR-045 |
| SDK-AUTH-UC-011 | 16 | Administrator | Performs a privileged operation that needs an admin role and a minimum assurance level. | SDK-AUTH-FR-021, SDK-AUTH-FR-025 |
| SDK-AUTH-UC-012 | 16 | Customer | Starts an operation that needs a higher assurance level and is sent back to sign in at that level. | SDK-AUTH-FR-021, SDK-AUTH-FR-028 |
| SDK-AUTH-UC-013 | 16 | Public channel | Reads public data with a channel client token and no end-user; only the public projection is returned. | SDK-AUTH-FR-005 |
| SDK-AUTH-UC-014 | 16 | Administrator | Removes a role from a user; within 5 minutes every service rejects the user's older tokens and the BFF obtains a new token. | SDK-AUTH-FR-008, SS-IAM-FR-021, SS-IAM-FR-062 |

## Decisions (SRS 1.3, page 6)

| ID | Decision | Status | Effect on this SDK |
|---|---|---|---|
| DR-01 | Token handling in the SDK uses Microsoft.Identity.Web on ASP.NET Core JwtBearer with the MSAL token cache. | Decided 02.11.2026 | Binding for SPEC-AUTH-003 and SPEC-AUTH-012 |
| DR-02 | Access decisions are in-process ASP.NET Core authorization policies in the SDK; the Rule Decision Engine is used for business decisions only. | Decided 02.11.2026 | Binding for SPEC-AUTH-007 |
| DR-03 | IAM is Entra ID plus Entra External ID, configured, with thin AKS integration components. Replaceability is by protocol and the UDP principal contract. No token introspection; consumers validate locally. | Decided 14.12.2026 (ADR-IAM-01) | Binding for SPEC-AUTH-003 and SPEC-AUTH-004 |
| DR-04 | Staff in the Abu Dhabi Government (ADGov) Entra tenant managed by DGE (UDP administrative unit, PIM and application roles applied by DGE); customers in new Entra External ID tenants with UAE data location, production and non-production separate. | Decided 14.12.2026 (ADR-IAM-02) | External. Sets the typical issuer list |
| DR-05 | UAE PASS through External ID custom OpenID Connect (SAML fallback), proven in staging before UAT; UAE PASS is the default external route, other routes only per SS-IAM-FR-007; assurance level from the UAE PASS user type; account keyed by its subject and linked to the Profile ID by Customer MDM; Emirates ID only in Customer MDM. | Decided 14.12.2026 (ADR-IAM-03) | External. Sets assurance values read by SPEC-AUTH-004 |
| DR-06 | TAMM is a channel, not an identity provider: service-to-service with an asserted end-user, or hand-over with UAE PASS single sign-on. No TAMM token exchange. | Decided 14.12.2026 (ADR-IAM-04); asserted user enabled per client after the ADAFSA-TAMM agreement | Binding for SPEC-AUTH-010 |

## Deviations (SRS 2.1, page 8)

The SRS states that the Auth SDK itself has no deviation.

| ID | Deviation | Effect on this SDK |
|---|---|---|
| SS-IAM-DEV-001 | Identity platform logs are not written through the Logging SDK. | External |
| SS-IAM-DEV-002 | Platform protocol endpoints do not use the UDP envelope or versioning. The Auth SDK translates failures into the common envelope. | SPEC-AUTH-005 |
| SS-IAM-DEV-003 | Steps inside the identity platform are not in the UDP trace. | External |
| SS-IAM-DEV-004 | No introspection endpoint; tokens are validated locally. | SPEC-AUTH-003 |
