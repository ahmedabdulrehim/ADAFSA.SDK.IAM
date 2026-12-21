# Architecture Analysis

Sources: SRS chapters 1 to 3, 9, 11, 12 and 15. Statements marked DP are proposals from the [Assumptions-Register.md](Assumptions-Register.md), not SRS text.

## 1. System context

```mermaid
flowchart LR
  CH["Channels: portals, mobile, external systems"] --> APIM["Azure API Management"]
  APIM -- "bearer token" --> SVC
  subgraph SVC["UDP service (.NET on AKS)"]
    SDK["Auth SDK (Part B)"] --> CODE["Service code: UDP principal only"]
  end
  subgraph IAM["Identity & Access Service (Part A)"]
    WF["Workforce tenant (Entra ID, ADGov)"]
    CU["Customer tenant (Entra External ID)"]
    INT["IAM integration components"]
  end
  SDK -. "metadata and keys, tokens" .-> WF
  SDK -. "metadata and keys, tokens" .-> CU
  SDK -. "acting-for check" .-> EDS["Empowerment & Delegation Service"]
  INT -- "identity events" --> MSG["Messaging SDK"]
  EDS -- "DelegationRevoked" --> MSG
  MSG --> SDK
  SDK -. "actor context" .-> AUD["Audit Trail SDK"]
  SDK -. "grants, revocation times" .-> CACHE["Caching SDK"]
  SDK -- "outbound token" --> DS["Downstream services"]
```

## 2. Responsibilities

| Concern | Auth SDK | Someone else |
|---|---|---|
| Issue tokens, run sign-in and MFA | No | IAM |
| Validate access tokens in the service | Yes | API Management validates first, in addition |
| Build the principal | Yes | - |
| Declare permissions and their requirements | Provides the mechanism | Service team |
| Decide resource ownership | Provides the handler interface | Service team |
| Decide who may act for whom | Asks and enforces | Empowerment & Delegation Service |
| Publish revocation events | No, consumes them | IAM integration components |
| Write audit events | Supplies the actor context | Audit Trail SDK |
| Start a step-up sign-in | Returns the challenge | BFF |
| Filter business data | No | Service, optionally with the Rule Decision Engine |

## 3. Request flow

```mermaid
sequenceDiagram
  participant C as Caller
  participant M as Auth SDK
  participant R as Delegation resolver
  participant S as Service code
  C->>M: Request, bearer token, optional acting-for header
  M->>M: Validate token with cached keys
  M->>M: Map claims to UDP principal
  M->>M: Compare iat with revocation time
  M->>M: Check asserted user against trusted clients
  M->>M: Check scope, role, caller type and assurance
  opt Acting-for header present
    M->>R: Subject, represented party, permission
    R-->>M: Grant with expiry, or no grant
  end
  M->>M: Final decision, including a required delegation context
  M->>S: Principal with Actor and OnBehalfOf
  S-->>C: Response
  Note over M,C: Any failure returns the common error envelope
```

The exact order and the outcome of each step are fixed in SPEC-AUTH-007 (DP-03).

## 4. Package structure

SRS chapter 15 asks for a core library, an ASP.NET Core integration and a test kit. The template allows several packages with one version.

| Package (DP-01) | Holds | Must not hold |
|---|---|---|
| `ADAFSA.Sdk.Auth` | Principal, claims mapping, permission model, delegation, revocation, outbound tokens, actor context | ASP.NET Core request pipeline types |
| `ADAFSA.Sdk.Auth.AspNetCore` | `AddUdpAuth`, `UseUdpAuth`, JwtBearer wiring, endpoint markers, error writer, health check | Business rules |
| `ADAFSA.Sdk.Auth.TestKit` | Test issuer, principal builders, fakes | Anything needed at run time in production |

```mermaid
flowchart TD
  ASP["ADAFSA.Sdk.Auth.AspNetCore"] --> CORE["ADAFSA.Sdk.Auth"]
  TK["ADAFSA.Sdk.Auth.TestKit"] --> ASP
  TK --> CORE
  ASP --> MIW["Microsoft.Identity.Web"]
  CORE --> MS["Microsoft.IdentityModel, MSAL"]
  CORE --> AD["Adapters to the Messaging and Caching SDKs"]
```

Workers and message consumers need the core package only. Microsoft.Identity.Web brings the ASP.NET Core framework with it, so it stays in the ASP.NET Core package. The Messaging and Caching SDKs receive the credential as the standard Azure type and need no reference to this SDK for it. **One possible cycle is open:** SRS 11.3 lets the Messaging SDK read `IActorContextProvider`, which is in this core package, while the core needs the Messaging SDK for events. Preferred answer: the Messaging SDK offers a hook for envelope fields and this SDK fills it (OQ-02).

## 5. State held by the SDK

| State | Place | Lifetime | Source |
|---|---|---|---|
| Signing keys | In process, Microsoft libraries | Up to `Auth.Keys.MaxCacheHours` | FR-002, FR-046 |
| Outbound tokens | In process, MSAL | Until shortly before expiry | FR-030, FR-046 |
| Positive delegation grants | Caching SDK | `Auth.Delegation.CacheSeconds`, not beyond the grant | FR-041 |
| Revoked-grant marker (DP-11) | Caching SDK | At least `Auth.Delegation.CacheSeconds` plus the longest resolver call | FR-041 |
| Revocation times | In process and Caching SDK | Token lifetime; see OQ-15 | FR-008 |
| Principal | Request and the work it starts | Request | FR-011 |

No token or key may enter the shared cache.

## 6. Architectural risks

1. **Circular dependency.** The SDK gives its credential to other SDKs and depends on them too. The credential must be built before settings are read (DP-16).
2. **Availability.** Delegated requests depend on the resolver. Other requests call no remote service once keys and the revocation set are loaded (DP-09).
3. **Contracts that do not exist yet.** The Delegation Service and Customer MDM have no SRS (Figure 1). The other SDK contracts were not supplied.
4. **One version for all packages.** A fix in the test kit releases a new version of the core as well (TCN-01).
