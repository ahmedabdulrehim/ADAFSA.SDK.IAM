using ADAFSA.Sdk.Auth.AspNetCore.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ADAFSA.Sdk.Auth.AspNetCore;

/// <summary>Registration of the Auth SDK for ASP.NET Core services (SPEC-AUTH-002, FR-006).</summary>
public static class AuthServiceCollectionExtensions
{
    /// <summary>
    /// Registers everything a web service needs: the core (<see cref="AuthCoreServiceCollectionExtensions.AddUdpAuthCore"/>),
    /// authentication and authorization. Safe to call more than once.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration that holds the <c>Auth</c> section.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddUdpAuth(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddUdpAuthCore(configuration);
        if (services.Any(d => d.ServiceType == typeof(AuthAspNetCoreMarker)))
        {
            return services;
        }

        services.AddSingleton<AuthAspNetCoreMarker>();
        services.AddAuthentication();
        services.AddAuthorization();
        services.AddSingleton<IErrorEnvelopeFormatter, MinimalErrorEnvelopeFormatter>();
        services.AddSingleton<AuthResponseWriter>();
        services.Replace(ServiceDescriptor.Singleton<IAuthorizationMiddlewareResultHandler, RefusalAuthorizationResultHandler>());
        return services;
    }
}

/// <summary>Shows that <see cref="AuthServiceCollectionExtensions.AddUdpAuth"/> was called.</summary>
internal sealed class AuthAspNetCoreMarker;
