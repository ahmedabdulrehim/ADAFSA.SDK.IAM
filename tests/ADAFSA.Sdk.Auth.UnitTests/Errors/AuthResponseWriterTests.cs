using System.Diagnostics;
using System.Text.Json;
using ADAFSA.Sdk.Auth.AspNetCore.Errors;
using ADAFSA.Sdk.Auth.Configuration;
using ADAFSA.Sdk.Auth.Telemetry;
using ADAFSA.Sdk.Auth.UnitTests.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Errors;

public sealed class AuthResponseWriterTests : IDisposable
{
    private readonly TelemetryCollector _collector = new();
    private readonly AuthTelemetry _telemetry;

    public AuthResponseWriterTests() => _telemetry = new AuthTelemetry(_collector, _collector, new AuthOptions(), isProduction: false);

    public void Dispose()
    {
        _telemetry.Dispose();
        _collector.Dispose();
    }

    private async Task<(HttpResponse Response, JsonElement Body)> Write(AuthRefusal refusal, Activity? activity = null)
    {
        var context = new DefaultHttpContext { TraceIdentifier = "request-1" };
        context.Response.Body = new MemoryStream();
        if (activity is not null)
        {
            context.Features.Set<IHttpActivityFeature>(new HttpActivityFeature(activity));
        }

        await new AuthResponseWriter(new MinimalErrorEnvelopeFormatter(), _telemetry).WriteAsync(context, refusal);
        context.Response.Body.Position = 0;
        return (context.Response, JsonDocument.Parse(context.Response.Body).RootElement.Clone());
    }

    [Theory]
    [InlineData((int)AuthOutcome.Unauthenticated, 401, "AUTH_UNAUTHENTICATED", "Bearer")]
    [InlineData((int)AuthOutcome.StepUpRequired, 401, "AUTH_STEP_UP_REQUIRED", "Bearer error=\"insufficient_user_authentication\", acr_values=\"High\"")]
    [InlineData((int)AuthOutcome.Forbidden, 403, "AUTH_FORBIDDEN", null)]
    [InlineData((int)AuthOutcome.DelegationDenied, 403, "AUTH_DELEGATION_DENIED", null)]
    [InlineData((int)AuthOutcome.DependencyUnavailable, 503, "AUTH_DEPENDENCY_UNAVAILABLE", null)]
    public async Task Each_outcome_gets_the_status_code_and_header_of_SPEC_AUTH_005(int outcome, int status, string code, string? header)
    {
        var (response, body) = await Write(new AuthRefusal((AuthOutcome)outcome, AuthReason.Other, "orders.approve", "High"));

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(header, response.Headers.WWWAuthenticate.Count == 0 ? null : response.Headers.WWWAuthenticate.ToString());
        Assert.Equal("application/json; charset=utf-8", response.ContentType);
        Assert.Equal("no-store", response.Headers.CacheControl.ToString());
        Assert.Equal(["errorCode", "correlationId"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal(code, body.GetProperty("errorCode").GetString());
    }

    [Theory]
    [InlineData((int)AuthOutcome.Forbidden)]
    [InlineData((int)AuthOutcome.DelegationDenied)]
    public async Task Body_of_a_403_names_no_permission_policy_or_role(int outcome)
    {
        var (response, body) = await Write(new AuthRefusal((AuthOutcome)outcome, AuthReason.PermissionMissing, "Orders.Approve", null, new TelemetryIdentity("subject-1", "client-1", "token-1")));

        var text = body.GetRawText() + string.Join(' ', response.Headers.Select(h => h.Key + h.Value));
        Assert.DoesNotContain("Orders", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("permission", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("subject-1", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Bodies_for_one_code_differ_only_in_the_correlation_ID()
    {
        var first = (await Write(new AuthRefusal(AuthOutcome.Unauthenticated, AuthReason.Lifetime))).Body;
        var second = (await Write(new AuthRefusal(AuthOutcome.Unauthenticated, AuthReason.Signature))).Body;

        Assert.Equal(first.GetProperty("errorCode").GetString(), second.GetProperty("errorCode").GetString());
        Assert.Equal(first.EnumerateObject().Count(), second.EnumerateObject().Count());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Basic")]
    [InlineData("High\", evil=\"1")]
    public async Task Step_up_header_names_only_a_known_level(string? level)
    {
        var (response, _) = await Write(new AuthRefusal(AuthOutcome.StepUpRequired, AuthReason.AssuranceTooLow, StepUpLevel: level));

        Assert.Equal("Bearer error=\"insufficient_user_authentication\"", response.Headers.WWWAuthenticate.ToString());
    }

    [Fact]
    public async Task Correlation_ID_is_the_trace_ID_and_the_log_record_has_the_same_one()
    {
        using var activity = new Activity("request").SetIdFormat(ActivityIdFormat.W3C).Start();

        var (_, body) = await Write(new AuthRefusal(AuthOutcome.Forbidden, AuthReason.PermissionMissing, "p"), activity);

        Assert.Equal(activity.TraceId.ToString(), body.GetProperty("correlationId").GetString());
        var record = Assert.Single(_collector.Logs);
        Assert.Equal(activity.TraceId.ToString(), record.Fields["CorrelationId"]);
        Assert.Single(_collector.Measurements, m => m.Instrument == AuthTelemetryNames.Denials);
    }

    [Fact]
    public async Task Without_a_trace_the_request_ID_is_the_correlation_ID()
    {
        var (_, body) = await Write(new AuthRefusal(AuthOutcome.DependencyUnavailable, AuthReason.KeysUnavailable));

        Assert.Equal("request-1", body.GetProperty("correlationId").GetString());
    }

    [Fact]
    public void Unknown_outcome_value_fails_closed_as_401()
    {
        Assert.Equal((401, "AUTH_UNAUTHENTICATED"), AuthResponseWriter.Map((AuthOutcome)99));
    }

    private sealed class HttpActivityFeature(Activity activity) : IHttpActivityFeature
    {
        public Activity Activity { get; set; } = activity;
    }
}
