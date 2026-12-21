using System.Diagnostics.Metrics;
using ADAFSA.Sdk.Auth.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ADAFSA.Sdk.Auth.Telemetry;

/// <summary>Builds the facade from the host's logging and metrics, so other code never touches them.</summary>
internal static class AuthTelemetryFactory
{
    private const string ProductionEnvironment = "PROD";

    public static AuthTelemetry Create(IServiceProvider services)
    {
        var loggerFactory = services.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        var meterFactory = services.GetService<IMeterFactory>() ?? new OwnMeterFactory();
        var environment = services.GetService<IHostEnvironment>()?.EnvironmentName;
        return new AuthTelemetry(
            loggerFactory.CreateLogger(AuthTelemetryNames.Source),
            meterFactory,
            services.GetRequiredService<IOptions<AuthOptions>>().Value,
            string.Equals(environment?.Trim(), ProductionEnvironment, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>For hosts without <c>AddMetrics</c>: meters still work, owned by the facade.</summary>
    private sealed class OwnMeterFactory : IMeterFactory
    {
        public Meter Create(MeterOptions options) => new(options);

        public void Dispose()
        {
        }
    }
}
