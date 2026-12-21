using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ADAFSA.Sdk.Auth.AspNetCore;
using ADAFSA.Sdk.Auth.IntegrationTests.Registration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace ADAFSA.Sdk.Auth.IntegrationTests.Errors;

public sealed class RefusalResponseTests
{
    private static async Task<WebApplication> Start(bool withScheme)
    {
        var builder = WebApplication.CreateBuilder(["--environment=PROD"]);
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(WorkerHostTests.ValidSettings());
        builder.Services.AddUdpAuth(builder.Configuration);
        if (withScheme)
        {
            builder.Services.AddAuthentication(HeaderUser.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, HeaderUser>(HeaderUser.SchemeName, null);
        }

        var app = builder.Build();
        app.UseUdpAuth();
        app.MapGet("/approve", () => "ok").RequireAuthorization(p => p.RequireRole("Orders.Approve"));
        await app.StartAsync();
        return app;
    }

    private static async Task<(HttpResponseMessage Response, Dictionary<string, string> Body)> Get(WebApplication app, string? user)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/approve", UriKind.Relative));
        if (user is not null)
        {
            request.Headers.Add(HeaderUser.Header, user);
        }

        var response = await app.GetTestClient().SendAsync(request);
        return (response, (await response.Content.ReadFromJsonAsync<Dictionary<string, string>>())!);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Anonymous_caller_gets_401_from_the_writer_with_or_without_a_scheme(bool withScheme)
    {
        await using var app = await Start(withScheme);

        var (response, body) = await Get(app, user: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.ToString());
        Assert.Equal("AUTH_UNAUTHENTICATED", body["errorCode"]);
        Assert.False(string.IsNullOrEmpty(body["correlationId"]));
    }

    [Fact]
    public async Task Caller_without_the_role_gets_403_that_names_no_role()
    {
        await using var app = await Start(withScheme: true);

        var (response, body) = await Get(app, "Orders.Read");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Empty(response.Headers.WwwAuthenticate);
        Assert.Equal("AUTH_FORBIDDEN", body["errorCode"]);
        Assert.DoesNotContain("Orders", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Caller_with_the_role_passes()
    {
        await using var app = await Start(withScheme: true);
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/approve", UriKind.Relative));
        request.Headers.Add(HeaderUser.Header, "Orders.Approve");

        using var response = await app.GetTestClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>Authenticates when the test header is present; its value is the role.</summary>
    private sealed class HeaderUser(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string SchemeName = "HeaderUser";
        public const string Header = "X-Test-Role";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
            Task.FromResult(Request.Headers.TryGetValue(Header, out var role)
                ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, role.ToString())], SchemeName)), SchemeName))
                : AuthenticateResult.NoResult());
    }
}
