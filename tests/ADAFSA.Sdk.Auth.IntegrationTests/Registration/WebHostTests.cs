using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ADAFSA.Sdk.Auth.AspNetCore;
using ADAFSA.Sdk.Auth.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ReferenceService;
using Xunit;

namespace ADAFSA.Sdk.Auth.IntegrationTests.Registration;

public sealed class WebHostTests
{
    internal static WebApplication ReferenceService(string environment, IDictionary<string, string?> settings) =>
        ReferenceServiceApp.Build([$"--environment={environment}"], builder =>
        {
            builder.WebHost.UseTestServer();
            builder.Configuration.Sources.Clear();
            builder.Configuration.AddInMemoryCollection(settings);
        });

    [Fact]
    public async Task Reference_service_registers_the_SDK_and_answers()
    {
        await using var app = ReferenceService("PROD", WorkerHostTests.ValidSettings());
        await app.StartAsync();

        using var response = await app.GetTestClient().GetAsync(new Uri("/minimal/ping", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(app.Services.GetService<IOptions<AuthOptions>>());
    }

    [Theory]
    [InlineData("PROD")]
    [InlineData("UAT")]
    [InlineData("DR")]
    [InlineData("PRDO")]
    public async Task Protected_environment_with_a_test_issuer_stops_before_the_server_starts(string environment)
    {
        var settings = WorkerHostTests.ValidSettings("TEST");
        settings["Auth:TestIssuer:IdentityPool"] = "Workforce";
        await using var app = ReferenceService(environment, settings);
        var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();

        var error = await Assert.ThrowsAsync<AuthConfigurationException>(() => app.StartAsync());

        Assert.Contains("Auth:Issuers:workforce:EnvironmentClass", error.Message, StringComparison.Ordinal);
        Assert.Contains("Auth:TestIssuer", error.Message, StringComparison.Ordinal);
        Assert.False(lifetime.ApplicationStarted.IsCancellationRequested);
    }

    [Fact]
    public async Task DR_with_production_issuers_starts()
    {
        await using var app = ReferenceService("DR", WorkerHostTests.ValidSettings());

        await app.StartAsync();
        await app.StopAsync();
    }

    [Fact]
    public void UseUdpAuth_without_AddUdpAuth_names_the_missing_call()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        using var app = builder.Build();

        var error = Assert.Throws<InvalidOperationException>(() => app.UseUdpAuth());

        Assert.Contains("AddUdpAuth", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Authentication_runs_before_authorization_and_repeated_calls_are_safe()
    {
        var builder = WebApplication.CreateBuilder(["--environment=PROD"]);
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(WorkerHostTests.ValidSettings());
        builder.Services.AddUdpAuth(builder.Configuration).AddUdpAuth(builder.Configuration);
        builder.Services.AddAuthentication(AlwaysAuthenticated.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, AlwaysAuthenticated>(AlwaysAuthenticated.SchemeName, null);
        await using var app = builder.Build();
        app.UseUdpAuth();
        app.UseUdpAuth();
        app.MapGet("/protected", () => "ok").RequireAuthorization();
        await app.StartAsync();

        using var response = await app.GetTestClient().GetAsync(new Uri("/protected", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private sealed class AlwaysAuthenticated(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "Always";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
            Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(
                new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "test")], SchemeName)), SchemeName)));
    }
}
