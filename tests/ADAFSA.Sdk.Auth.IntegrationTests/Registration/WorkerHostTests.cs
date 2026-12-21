using ADAFSA.Sdk.Auth;
using ADAFSA.Sdk.Auth.Configuration;
using ADAFSA.Sdk.Auth.Resilience;
using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace ADAFSA.Sdk.Auth.IntegrationTests.Registration;

public sealed class WorkerHostTests
{
    internal static Dictionary<string, string?> ValidSettings(string issuerClass = "PROD") => new()
    {
        ["Auth:Issuers:workforce:MetadataAddress"] = "https://login.example/.well-known/openid-configuration",
        ["Auth:Issuers:workforce:Audiences:0"] = "api://udp-service",
        ["Auth:Issuers:workforce:IdentityPool"] = "Workforce",
        ["Auth:Issuers:workforce:Profile"] = "EntraWorkforce",
        ["Auth:Issuers:workforce:EnvironmentClass"] = issuerClass,
        ["Auth:Delegation:ResolverAddress"] = "https://delegation.example/",
    };

    private static IHost Worker(string environment, IDictionary<string, string?> settings, int registrations = 1)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = environment, DisableDefaults = true });
        builder.Configuration.AddInMemoryCollection(settings);
        for (var i = 0; i < registrations; i++)
        {
            builder.Services.AddUdpAuthCore(builder.Configuration);
        }

        return builder.Build();
    }

    [Fact]
    public async Task Worker_host_starts_without_ASP_NET_Core_and_reads_the_settings()
    {
        using var host = Worker("PROD", ValidSettings());

        await host.StartAsync();

        var options = host.Services.GetRequiredService<IOptions<AuthOptions>>().Value;
        Assert.Equal("Workforce", options.Issuers["workforce"].IdentityPool);
        Assert.Equal(["RS256"], options.AllowedAlgorithms);
        Assert.Same(host.Services.GetRequiredService<AuthTelemetry>(), host.Services.GetRequiredService<AuthTelemetry>());
        Assert.NotNull(host.Services.GetRequiredService<AuthResiliencePipelines>().For(AuthDependency.Metadata, "workforce"));
        await host.StopAsync();
    }

    [Fact]
    public async Task Three_mistakes_stop_the_start_with_one_message_naming_all_three()
    {
        var settings = ValidSettings();
        settings["Auth:Issuers:workforce:MetadataAddress"] = "http://login.example/metadata";
        settings["Auth:ClockSkewMinutes"] = "-1";
        settings.Remove("Auth:Delegation:ResolverAddress");
        using var host = Worker("PROD", settings);

        var error = await Assert.ThrowsAsync<AuthConfigurationException>(() => host.StartAsync());

        Assert.Equal(3, error.Errors.Count);
        Assert.Contains("Auth:Issuers:workforce:MetadataAddress", error.Message, StringComparison.Ordinal);
        Assert.Contains("Auth:ClockSkewMinutes", error.Message, StringComparison.Ordinal);
        Assert.Contains("Auth:Delegation:ResolverAddress", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Repeated_registration_is_safe()
    {
        using var host = Worker("PROD", ValidSettings(), registrations: 3);

        await host.StartAsync();

        Assert.Single(host.Services.GetServices<IValidateOptions<AuthOptions>>());
        await host.StopAsync();
    }

    [Theory]
    [InlineData("DEV", "TEST", true)]
    [InlineData("TEST", "DEV", true)]
    [InlineData("PROD", "TEST", false)]
    [InlineData("UAT", "DEV", false)]
    [InlineData("PRDO", "TEST", false)]
    [InlineData("DR", "PROD", true)]
    public async Task Guard_uses_the_host_environment(string environment, string issuerClass, bool starts)
    {
        using var host = Worker(environment, ValidSettings(issuerClass));

        var error = await Record.ExceptionAsync(() => host.StartAsync());

        Assert.Equal(starts, error is null);
        if (!starts)
        {
            Assert.Contains("Auth:Issuers:workforce:EnvironmentClass", Assert.IsType<AuthConfigurationException>(error).Message, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("DEV", true)]
    [InlineData("UAT", false)]
    public async Task Empty_test_issuer_section_counts_as_configuration(string environment, bool starts)
    {
        var settings = ValidSettings();
        settings["Auth:TestIssuer"] = string.Empty;
        using var host = Worker(environment, settings);

        Assert.Equal(starts, await Record.ExceptionAsync(() => host.StartAsync()) is null);
    }
}
