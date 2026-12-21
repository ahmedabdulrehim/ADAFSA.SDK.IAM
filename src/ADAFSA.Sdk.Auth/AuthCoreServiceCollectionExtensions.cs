using ADAFSA.Sdk.Auth.Caching;
using ADAFSA.Sdk.Auth.Configuration;
using ADAFSA.Sdk.Auth.Resilience;
using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace ADAFSA.Sdk.Auth;

/// <summary>Registration of the Auth SDK core for every host, including workers without HTTP (DP-04).</summary>
public static class AuthCoreServiceCollectionExtensions
{
    /// <summary>
    /// Reads the <c>Auth</c> settings and checks them, with the environment guard, when the host
    /// starts and before it takes traffic. Safe to call more than once; later calls have no effect.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration that holds the <c>Auth</c> section.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddUdpAuthCore(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (services.Any(d => d.ServiceType == typeof(AuthCoreMarker)))
        {
            return services;
        }

        services.AddSingleton<AuthCoreMarker>();
        services.AddOptions<AuthOptions>()
            .Configure(options => AuthConfiguration.Bind(configuration, options))
            .ValidateOnStart();
        services.AddSingleton<IAuthOptionsRule>(provider => new EnvironmentGuard(
            provider.GetService<IHostEnvironment>()?.EnvironmentName,
            AuthConfiguration.HasTestIssuerSection(configuration)));
        services.AddSingleton<IValidateOptions<AuthOptions>, AuthOptionsStartupValidation>();
        services.AddSingleton(AuthTelemetryFactory.Create);
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<AuthSharedCache>();
        services.AddSingleton(sp => new AuthResiliencePipelines(sp.GetRequiredService<IOptions<AuthOptions>>().Value, sp.GetRequiredService<TimeProvider>()));
        return services;
    }

    /// <summary>Shows that the core is registered.</summary>
    internal sealed class AuthCoreMarker;
}

/// <summary>Runs the settings validator and every feature rule when the options are first built.</summary>
internal sealed class AuthOptionsStartupValidation(IEnumerable<IAuthOptionsRule> rules) : IValidateOptions<AuthOptions>
{
    /// <summary>Throws <see cref="AuthConfigurationException"/>, so the host gets the full list of errors.</summary>
    public ValidateOptionsResult Validate(string? name, AuthOptions options)
    {
        if (name != Options.DefaultName)
        {
            return ValidateOptionsResult.Skip;
        }

        new AuthOptionsValidator(rules).ThrowIfInvalid(options);
        return ValidateOptionsResult.Success;
    }
}
