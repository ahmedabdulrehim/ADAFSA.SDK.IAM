using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace ADAFSA.Sdk.Auth.AspNetCore.Errors;

/// <summary>
/// Replaces the framework's challenge and forbid at the end of authorization, so every refusal
/// of the authorization middleware goes through <see cref="AuthResponseWriter"/>.
/// </summary>
internal sealed class RefusalAuthorizationResultHandler(AuthResponseWriter writer) : IAuthorizationMiddlewareResultHandler
{
    public Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(authorizeResult);

        if (authorizeResult.Challenged)
        {
            var reason = context.Request.Headers.ContainsKey(HeaderNames.Authorization) ? AuthReason.Other : AuthReason.Missing;
            return writer.WriteAsync(context, new AuthRefusal(AuthOutcome.Unauthenticated, reason));
        }

        if (authorizeResult.Forbidden)
        {
            return writer.WriteAsync(context, new AuthRefusal(AuthOutcome.Forbidden, AuthReason.PermissionMissing));
        }

        return next(context);
    }
}
