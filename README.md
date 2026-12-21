# ADAFSA Auth SDK

Validates access tokens, builds one UDP principal, protects endpoints by permission and
calls other services with the right identity. UDP backend services and workers take it as
NuGet packages from the internal `adafsa-sdk` feed.

| Package | Use |
|---|---|
| `ADAFSA.Sdk.Auth` | Core: settings, principal, validation, authorization, outbound identity. Works in worker hosts. |
| `ADAFSA.Sdk.Auth.AspNetCore` | ASP.NET Core registration, middleware and endpoint protection. |
| `ADAFSA.Sdk.Auth.TestKit` | Test issuer and helpers for service tests. Never reference it from a production host. |

The packages are in development (version base `0.1`). They are unsigned and for internal
use only until package signing is decided (OQ-22).

## Build and test

Requires the .NET SDK pinned in `global.json`.

```powershell
dotnet restore ADAFSA.Sdk.Auth.slnx --locked-mode
dotnet build ADAFSA.Sdk.Auth.slnx -c Release
dotnet test ADAFSA.Sdk.Auth.slnx -c Release
```

The shared pipeline template `ADAFSA.Sdk.Templates` builds, scans and publishes the
packages. Requirements, specifications and the backlog are in [`docs/`](docs/).
