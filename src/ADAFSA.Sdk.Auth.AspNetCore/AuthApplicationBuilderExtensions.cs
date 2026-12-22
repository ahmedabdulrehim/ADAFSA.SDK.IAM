using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ADAFSA.Sdk.Auth.AspNetCore;

/// <summary>Middleware registration of the Auth SDK (SPEC-AUTH-002, FR-006).</summary>
public static class AuthApplicationBuilderExtensions
{
    private const string AppliedKey = "ADAFSA.Sdk.Auth.UseUdpAuth";

    /// <summary>
    /// Adds authentication and then authorization, in this order. A second call has no effect.
    /// The SDK does not check the order against routing (DP-29).
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The same application builder.</returns>
    /// <exception cref="InvalidOperationException"><c>AddUdpAuth</c> was not called.</exception>
    public static IApplicationBuilder UseUdpAuth(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        if (app.ApplicationServices.GetService<AuthAspNetCoreMarker>() is null)
        {
            throw new InvalidOperationException(
                "UseUdpAuth needs the Auth SDK services. Call services.AddUdpAuth(configuration) when building the host.");
        }

        if (app.Properties.ContainsKey(AppliedKey))
        {
            return app;
        }

        app.Properties[AppliedKey] = true;
        app.UseAuthentication();
        app.UseAuthorization();
        return app;
    }
}
