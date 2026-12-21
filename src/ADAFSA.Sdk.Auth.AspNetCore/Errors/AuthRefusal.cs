using ADAFSA.Sdk.Auth.Telemetry;

namespace ADAFSA.Sdk.Auth.AspNetCore.Errors;

/// <summary>
/// A refusal decided by authentication, endpoint protection, authorization or delegation
/// (SPEC-AUTH-005). Only <see cref="AuthResponseWriter"/> turns it into a response.
/// </summary>
/// <param name="Outcome">One of the five outcomes.</param>
/// <param name="Reason">Reason category; goes to logs and metrics, never to the caller.</param>
/// <param name="Permission">The missing permission, for logs and metrics only.</param>
/// <param name="StepUpLevel">The level a step-up must reach: <c>Verified</c> or <c>High</c>.</param>
/// <param name="Identity">Who was refused, for logs only.</param>
internal readonly record struct AuthRefusal(
    AuthOutcome Outcome,
    AuthReason Reason,
    string? Permission = null,
    string? StepUpLevel = null,
    TelemetryIdentity Identity = default);
