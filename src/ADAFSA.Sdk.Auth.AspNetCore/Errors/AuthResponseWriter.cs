using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace ADAFSA.Sdk.Auth.AspNetCore.Errors;

/// <summary>
/// The only component that answers 401, 403 or 503 (SPEC-AUTH-005, FR-050 to FR-052). Bodies for
/// the same code differ only in the correlation ID; nothing names the failed check, policy,
/// permission or role. The step-up level is the one exception (FR-028).
/// </summary>
internal sealed class AuthResponseWriter(IErrorEnvelopeFormatter formatter, AuthTelemetry telemetry)
{
    /// <summary>Levels a step-up may ask for; anything else is left out of the header.</summary>
    private static readonly HashSet<string> StepUpLevels = new(StringComparer.Ordinal) { "Verified", "High" };

    /// <summary>Writes the refusal and reports it to telemetry once.</summary>
    public async Task WriteAsync(HttpContext context, AuthRefusal refusal)
    {
        ArgumentNullException.ThrowIfNull(context);

        var (status, code) = Map(refusal.Outcome);
        var correlationId = CorrelationId(context);
        telemetry.Refused(refusal.Outcome, refusal.Reason, refusal.Permission, refusal.Identity, correlationId);
        if (context.Response.HasStarted)
        {
            return;
        }

        var response = context.Response;
        response.Clear();
        response.StatusCode = status;
        response.Headers.CacheControl = "no-store";
        var challenge = Challenge(refusal);
        if (challenge is not null)
        {
            response.Headers.WWWAuthenticate = challenge;
        }

        await formatter.WriteAsync(response, code, correlationId, context.RequestAborted).ConfigureAwait(false);
    }

    /// <summary>The table of SPEC-AUTH-005 section 11. An unknown value fails closed as 401.</summary>
    internal static (int Status, string Code) Map(AuthOutcome outcome) => outcome switch
    {
        AuthOutcome.StepUpRequired => (StatusCodes.Status401Unauthorized, "AUTH_STEP_UP_REQUIRED"),
        AuthOutcome.Forbidden => (StatusCodes.Status403Forbidden, "AUTH_FORBIDDEN"),
        AuthOutcome.DelegationDenied => (StatusCodes.Status403Forbidden, "AUTH_DELEGATION_DENIED"),
        AuthOutcome.DependencyUnavailable => (StatusCodes.Status503ServiceUnavailable, "AUTH_DEPENDENCY_UNAVAILABLE"),
        _ => (StatusCodes.Status401Unauthorized, "AUTH_UNAUTHENTICATED"),
    };

    private static string? Challenge(AuthRefusal refusal) => refusal.Outcome switch
    {
        AuthOutcome.StepUpRequired when refusal.StepUpLevel is not null && StepUpLevels.Contains(refusal.StepUpLevel) =>
            $"Bearer error=\"insufficient_user_authentication\", acr_values=\"{refusal.StepUpLevel}\"",
        AuthOutcome.StepUpRequired => "Bearer error=\"insufficient_user_authentication\"",
        AuthOutcome.Forbidden or AuthOutcome.DelegationDenied or AuthOutcome.DependencyUnavailable => null,
        _ => "Bearer",
    };

    /// <summary>Interim rule of OQ-03: the trace ID of the request; the request ID if there is no trace.</summary>
    private static string CorrelationId(HttpContext context) =>
        context.Features.Get<IHttpActivityFeature>()?.Activity.TraceId.ToString() ?? context.TraceIdentifier;
}
