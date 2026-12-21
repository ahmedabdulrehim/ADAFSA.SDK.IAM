# Configuration reference

The SDK reads the `Auth` section once at start-up (SRS 14.2, SPEC-AUTH-002). `<name>` is a
key you choose; `<n>` is a list position. Settings marked **Stops** make start-up fail with one
`AuthConfigurationException` that lists every broken setting by name, never by value.
A unit test keeps this table in step with the settings model.

The environment comes from the .NET host environment name, never from `Auth`. Only `DEV`
and `TEST` are open. Every other or missing name is protected (DP-07).

## Issuers and tokens (SPEC-AUTH-002, SPEC-AUTH-003)

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Issuers:<name>:MetadataAddress` | Required | Missing, not absolute HTTPS, used by another issuer | `https://login.microsoftonline.com/<tenant>/v2.0/.well-known/openid-configuration` |
| `Auth:Issuers:<name>:Audiences` | Required | No audience | `["api://orders"]` |
| `Auth:Issuers:<name>:IdentityPool` | Required | Missing | `Workforce` |
| `Auth:Issuers:<name>:Profile` | Required | Missing, or neither built-in (`EntraWorkforce`, `EntraCustomer`) nor under `Auth:ClaimsMapping` | `EntraWorkforce` |
| `Auth:Issuers:<name>:EnvironmentClass` | Required | Not `DEV`, `TEST` or `PROD`; not `PROD` in a protected environment | `PROD` |
| `Auth:ClockSkewMinutes` | 5 | Below 0 | `5` |
| `Auth:AllowedAlgorithms` | `RS256` | - | `["RS256"]` |
| `Auth:Keys:MaxCacheHours` | 24 | Below 1 | `24` |

At least one issuer is required. The issuer name `udp-test-issuer` is reserved and stops
start-up in every environment (DP-22).

## Claims mapping (SPEC-AUTH-004)

A profile names the claim behind each principal field. Unset fields use the built-in profile.

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:ClaimsMapping:<name>:SubjectId` | Built-in | - | `oid` |
| `Auth:ClaimsMapping:<name>:IdentityTenantId` | Built-in | - | `tid` |
| `Auth:ClaimsMapping:<name>:ClientId` | Built-in | - | `["azp", "appid"]` |
| `Auth:ClaimsMapping:<name>:Roles` | Built-in | - | `roles` |
| `Auth:ClaimsMapping:<name>:Scopes` | Built-in | - | `scp` |
| `Auth:ClaimsMapping:<name>:OrgUnitId` | Built-in | - | `orgUnit` |
| `Auth:ClaimsMapping:<name>:IdentityProvider` | Built-in | - | `idp` |
| `Auth:ClaimsMapping:<name>:DisplayName` | Built-in | - | `name` |
| `Auth:ClaimsMapping:<name>:TokenId` | Built-in | - | `uti` |
| `Auth:ClaimsMapping:<name>:AssuranceRules:<n>:Claim` | None | - | `acr` |
| `Auth:ClaimsMapping:<name>:AssuranceRules:<n>:Value` | None | - | `p1_high` |
| `Auth:ClaimsMapping:<name>:AssuranceRules:<n>:Level` | None | Not `Basic`, `Verified` or `High` | `High` |
| `Auth:ClaimsMapping:<name>:ApplicationMarker:Claim` | Built-in | - | `idtyp` |
| `Auth:ClaimsMapping:<name>:ApplicationMarker:Value` | Built-in | - | `app` |

## Authorization and outbound calls (SPEC-AUTH-007, SPEC-AUTH-012)

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Assurance:MinimumByPermission:<name>` | Empty | Not `Basic`, `Verified` or `High` | `"orders.approve": "Verified"` |
| `Auth:Outbound:<name>:Mode` | On-behalf-of with a user, otherwise workload; external clients get no UDP token | Not `Workload`, `OnBehalfOf` or `Forward` | `Workload` |
| `Auth:Outbound:<name>:Audience` | None | - | `api://payments` |
| `Auth:Outbound:<name>:External` | `false` | - | `false` |

## Delegation and asserted users (SPEC-AUTH-008, SPEC-AUTH-010)

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Delegation:Enabled` | `true` | - | `true` |
| `Auth:Delegation:HeaderName` | `X-UDP-Acting-For` | - | `X-UDP-Acting-For` |
| `Auth:Delegation:ResolverAddress` | None | Missing while delegation is enabled | `https://delegation.udp.example/` |
| `Auth:Delegation:CacheSeconds` | 60 | Below 0 (0 switches the cache off) | `60` |
| `Auth:AssertedUser:TrustedClients` | Empty | - | `["tamm-channel"]` |

## Revocation (SPEC-AUTH-011)

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Revocation:Enabled` | `true` | - | `true` |
| `Auth:Revocation:MaxLagSeconds` | 300 | Below 1 | `300` |

## Resilience (SPEC-AUTH-013)

The SDK ships no invented values (OQ-25). Until the platform defaults are decided the policy is
`Custom`, and each pipeline takes its values from configuration. A value that is not set leaves
its part of the pipeline out: no timeout, no retry, no circuit breaker or no limit.

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Resilience:Policy` | `Custom` | Not `Custom` | `Custom` |
| `Auth:Resilience:Metadata:TimeoutSeconds` | None | Below 1 | `10` |
| `Auth:Resilience:Metadata:Retries` | None | Below 0 | `2` |
| `Auth:Resilience:Metadata:BreakerFailureRatio` | None | Not above 0 and at most 1; set without `BreakSeconds` | `0.5` |
| `Auth:Resilience:Metadata:BreakSeconds` | None | Below 1; set without `BreakerFailureRatio` | `30` |
| `Auth:Resilience:Metadata:MaxParallelCalls` | None | Below 1 | Not used |
| `Auth:Resilience:TokenEndpoint:TimeoutSeconds` | None | Below 1 | `10` |
| `Auth:Resilience:TokenEndpoint:Retries` | None | Below 0 | `2` |
| `Auth:Resilience:TokenEndpoint:BreakerFailureRatio` | None | Not above 0 and at most 1; set without `BreakSeconds` | `0.5` |
| `Auth:Resilience:TokenEndpoint:BreakSeconds` | None | Below 1; set without `BreakerFailureRatio` | `30` |
| `Auth:Resilience:TokenEndpoint:MaxParallelCalls` | None | Below 1 | Not used |
| `Auth:Resilience:Resolver:TimeoutSeconds` | None | Below 1 | `2` |
| `Auth:Resilience:Resolver:Retries` | None | Below 0 | `1` |
| `Auth:Resilience:Resolver:BreakerFailureRatio` | None | Not above 0 and at most 1; set without `BreakSeconds` | `0.5` |
| `Auth:Resilience:Resolver:BreakSeconds` | None | Below 1; set without `BreakerFailureRatio` | `30` |
| `Auth:Resilience:Resolver:MaxParallelCalls` | None | Below 1 | `16` |

## Performance and logging (SPEC-AUTH-014)

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:Performance:P95Ms` | 2 | Below 1 | `2` |
| `Auth:Logging:SuccessEvents` | Unset = off; always off in PROD (OQ-24) | - | `false` |

## Test issuer (SPEC-AUTH-015)

DEV and TEST only. In any other environment any content of `Auth:TestIssuer`, even an empty
section, stops start-up (SEC-003). The test kit supplies the keys and metadata.

| Setting | Default | Stops start-up when | Example |
|---|---|---|---|
| `Auth:TestIssuer:Audiences` | None | Section present in a protected environment | `["api://orders"]` |
| `Auth:TestIssuer:IdentityPool` | None | Section present in a protected environment | `Workforce` |
| `Auth:TestIssuer:Profile` | None | Unknown profile; section present in a protected environment | `EntraWorkforce` |
