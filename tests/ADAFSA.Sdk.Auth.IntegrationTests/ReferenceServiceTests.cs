using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using ADAFSA.Sdk.Auth.IntegrationTests.Registration;
using Xunit;

namespace ADAFSA.Sdk.Auth.IntegrationTests;

public sealed class ReferenceServiceTests
{
    [Theory]
    [InlineData("/minimal/ping", "minimal")]
    [InlineData("/controller/ping", "controller")]
    public async Task Endpoint_answers_for_minimal_api_and_controller(string path, string expectedSource)
    {
        await using var app = WebHostTests.ReferenceService("PROD", WorkerHostTests.ValidSettings());
        await app.StartAsync();
        using var client = app.GetTestClient();

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));
        var body = await response.Content.ReadFromJsonAsync<PingResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedSource, body?.Source);
    }

    private sealed record PingResponse(string Source);
}
