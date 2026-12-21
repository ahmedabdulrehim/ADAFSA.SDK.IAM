using ADAFSA.Sdk.Auth.Configuration;
using ADAFSA.Sdk.Auth.Telemetry;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Telemetry;

public sealed class AuthTelemetryTests : IDisposable
{
    private const string Token = "eyJhbGciOiJSUzI1NiJ9.eyJzdWIiOiIxMjMifQ.c2lnbmF0dXJl";
    private readonly TelemetryCollector _collector = new();

    public void Dispose() => _collector.Dispose();

    private AuthTelemetry Create(bool? successEvents = null, bool isProduction = false)
    {
        var options = new AuthOptions();
        options.Issuers["workforce"] = new IssuerOptions();
        options.Outbound["payments"] = new OutboundClientOptions();
        options.Logging.SuccessEvents = successEvents;
        return new AuthTelemetry(_collector, _collector, options, isProduction);
    }

    [Fact]
    public void Refusal_writes_one_record_with_the_fields_and_counts_one_denial()
    {
        using var telemetry = Create();

        telemetry.Refused(AuthOutcome.Forbidden, AuthReason.PermissionMissing, "orders.approve", new TelemetryIdentity("subject-1", "client-1", "token-id-1"));

        var record = Assert.Single(_collector.Logs);
        Assert.Equal("AuthRefused", record.EventName);
        Assert.Equal(AuthOutcome.Forbidden, record.Fields["Outcome"]);
        Assert.Equal("permission_missing", record.Fields["Reason"]);
        Assert.Equal("orders.approve", record.Fields["Permission"]);
        Assert.Equal("subject-1", record.Fields["SubjectId"]);
        Assert.Equal(TelemetryIdentity.Hash("token-id-1"), record.Fields["TokenIdHash"]);
        Assert.DoesNotContain("token-id-1", record.Message, StringComparison.Ordinal);
        var denial = Assert.Single(_collector.Measurements, m => m.Instrument == AuthTelemetryNames.Denials);
        Assert.Equal("orders.approve", denial.Tags["permission"]);
        Assert.False(denial.Tags.ContainsKey("subject"));
    }

    [Fact]
    public void Token_shaped_identifier_never_reaches_the_log()
    {
        using var telemetry = Create();

        telemetry.Refused(AuthOutcome.Unauthenticated, AuthReason.Signature, null, new TelemetryIdentity(Token, Token, Token));

        var record = Assert.Single(_collector.Logs);
        Assert.DoesNotContain(Token, record.Message, StringComparison.Ordinal);
        Assert.Equal("unknown", record.Fields["SubjectId"]);
        Assert.Equal("unknown", record.Fields["ClientId"]);
    }

    [Fact]
    public void Labels_outside_the_configured_names_become_unknown()
    {
        using var telemetry = Create();

        telemetry.TokenValidated("WORKFORCE", AuthResult.Success, AuthReason.None, TimeSpan.FromMilliseconds(1), default);
        telemetry.TokenValidated("https://evil.example/", AuthResult.Failure, AuthReason.Issuer, TimeSpan.Zero, default);
        telemetry.OutboundToken("attacker", "Impersonate", AuthResult.Failure, TimeSpan.Zero);

        var validations = _collector.Measurements.Where(m => m.Instrument == AuthTelemetryNames.Validations).ToList();
        Assert.Equal(["workforce", "unknown"], validations.Select(m => m.Tags["issuer"]));
        Assert.Equal(["none", "issuer"], validations.Select(m => m.Tags["reason"]));
        var outbound = Assert.Single(_collector.Measurements, m => m.Instrument == AuthTelemetryNames.OutboundTokens);
        Assert.Equal("unknown", outbound.Tags["client"]);
        Assert.Equal("unknown", outbound.Tags["mode"]);
    }

    [Theory]
    [InlineData(null, false, false)]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void Success_events_are_logged_only_when_switched_on_outside_production(bool? setting, bool isProduction, bool logged)
    {
        using var telemetry = Create(setting, isProduction);

        telemetry.TokenValidated("workforce", AuthResult.Success, AuthReason.None, TimeSpan.Zero, default);

        Assert.Equal(logged, _collector.Logs.Any(l => l.EventName == "AuthTokenValidated"));
    }

    [Fact]
    public void Failing_logger_does_not_change_the_callers_result()
    {
        using var telemetry = Create(successEvents: true);
        _collector.FailLogging = true;

        var error = Record.Exception(() =>
        {
            telemetry.Refused(AuthOutcome.Forbidden, AuthReason.PermissionMissing, "p", default);
            telemetry.TokenValidated("workforce", AuthResult.Success, AuthReason.None, TimeSpan.Zero, default);
            telemetry.KeyRefreshed("workforce", AuthResult.Failure);
            telemetry.OutboundToken("payments", "Workload", AuthResult.Failure, TimeSpan.Zero);
        });

        Assert.Null(error);
        Assert.Contains(_collector.Measurements, m => m.Instrument == AuthTelemetryNames.KeyRefreshes);
    }

    [Fact]
    public void Spans_use_the_fixed_names()
    {
        using var telemetry = Create();

        foreach (var span in Enum.GetValues<AuthSpan>())
        {
            using var activity = telemetry.StartSpan(span);
        }

        Assert.Equal(
            [AuthTelemetryNames.ValidationSpan, AuthTelemetryNames.RevocationSpan, AuthTelemetryNames.AuthorizationSpan, AuthTelemetryNames.DelegationSpan, AuthTelemetryNames.TokenAcquisitionSpan],
            _collector.Spans);
    }
}
