using System.Diagnostics;
using System.Diagnostics.Metrics;
using ADAFSA.Sdk.Auth.Configuration;
using Microsoft.Extensions.Logging;

namespace ADAFSA.Sdk.Auth.Telemetry;

/// <summary>
/// The only place where SDK code logs, counts or starts spans (SPEC-AUTH-002, SPEC-AUTH-014).
/// Methods take identifiers, enumerations and configured names only; no method accepts a token
/// or a claim. Label values outside the configured names become <c>unknown</c>. A failure of the
/// telemetry system never reaches the caller.
/// </summary>
internal sealed partial class AuthTelemetry : IDisposable
{
    private static readonly string[] OutboundModes = ["Workload", "OnBehalfOf", "Forward", "None"];

    private readonly ILogger _logger;
    private readonly Meter _meter;
    private readonly ActivitySource _activitySource = new(AuthTelemetryNames.Source);
    private readonly HashSet<string> _issuers;
    private readonly HashSet<string> _clients;
    private readonly bool _successEvents;
    private readonly Counter<long> _validations;
    private readonly Counter<long> _denials;
    private readonly Counter<long> _keyRefreshes;
    private readonly Counter<long> _outboundTokens;
    private readonly Counter<long> _delegationCalls;
    private readonly Histogram<double> _validationDuration;
    private readonly Histogram<double> _outboundTokenDuration;
    private readonly Histogram<double> _delegationDuration;

    public AuthTelemetry(ILogger logger, IMeterFactory meterFactory, AuthOptions options, bool isProduction)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        ArgumentNullException.ThrowIfNull(options);
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _issuers = new HashSet<string>(options.Issuers.Keys.Append(TestIssuerOptions.ReservedName), StringComparer.OrdinalIgnoreCase);
        _clients = new HashSet<string>(options.Outbound.Keys, StringComparer.OrdinalIgnoreCase);
        _successEvents = !isProduction && options.Logging.SuccessEvents == true;

        _meter = meterFactory.Create(AuthTelemetryNames.Source);
        _validations = _meter.CreateCounter<long>(AuthTelemetryNames.Validations);
        _denials = _meter.CreateCounter<long>(AuthTelemetryNames.Denials);
        _keyRefreshes = _meter.CreateCounter<long>(AuthTelemetryNames.KeyRefreshes);
        _outboundTokens = _meter.CreateCounter<long>(AuthTelemetryNames.OutboundTokens);
        _delegationCalls = _meter.CreateCounter<long>(AuthTelemetryNames.DelegationCalls);
        _validationDuration = _meter.CreateHistogram<double>(AuthTelemetryNames.ValidationDuration, "ms");
        _outboundTokenDuration = _meter.CreateHistogram<double>(AuthTelemetryNames.OutboundTokenDuration, "ms");
        _delegationDuration = _meter.CreateHistogram<double>(AuthTelemetryNames.DelegationDuration, "ms");
    }

    /// <summary>Starts a span, or returns <see langword="null"/> when nobody listens or telemetry fails.</summary>
    public Activity? StartSpan(AuthSpan span)
    {
        try
        {
            return _activitySource.StartActivity(span switch
            {
                AuthSpan.Validation => AuthTelemetryNames.ValidationSpan,
                AuthSpan.RevocationCheck => AuthTelemetryNames.RevocationSpan,
                AuthSpan.Authorization => AuthTelemetryNames.AuthorizationSpan,
                AuthSpan.DelegationCheck => AuthTelemetryNames.DelegationSpan,
                _ => AuthTelemetryNames.TokenAcquisitionSpan,
            });
        }
#pragma warning disable CA1031 // Telemetry must never change the caller's result (SPEC-AUTH-014 section 15).
        catch (Exception)
#pragma warning restore CA1031
        {
            return null;
        }
    }

    /// <summary>A token was validated or refused by validation.</summary>
    public void TokenValidated(string? issuer, AuthResult result, AuthReason reason, TimeSpan duration, TelemetryIdentity identity) => Safely(() =>
    {
        var issuerLabel = Known(_issuers, issuer);
        _validations.Add(1, new("issuer", issuerLabel), new("result", result.ToString()), new("reason", reason.ToLabel()));
        _validationDuration.Record(duration.TotalMilliseconds, new KeyValuePair<string, object?>("issuer", issuerLabel));
        if (result != AuthResult.Success || !_successEvents)
        {
            return;
        }

        if (_logger.IsEnabled(LogLevel.Information))
        {
            var traceId = TraceId();
            LogValidated(issuerLabel, identity.SubjectId, identity.ClientId, identity.TokenIdHash, traceId);
        }
    });

    /// <summary>A request was refused with 401, 403 or 503. Call exactly once per refusal.</summary>
    /// <param name="correlationId">The ID written to the response; defaults to the trace ID.</param>
    public void Refused(AuthOutcome outcome, AuthReason reason, string? permission, TelemetryIdentity identity, string? correlationId = null) => Safely(() =>
    {
        _denials.Add(1, new("permission", permission ?? "none"), new("outcome", outcome.ToString()));
        if (_logger.IsEnabled(LogLevel.Warning))
        {
            // Interim rule of OQ-03: the correlation ID is the trace ID of the request.
            var traceId = TraceId();
            LogRefused(outcome, reason.ToLabel(), permission, identity.SubjectId, identity.ClientId, identity.TokenIdHash, correlationId ?? traceId, traceId);
        }
    });

    /// <summary>Signing keys of an issuer were refreshed, or the refresh failed.</summary>
    public void KeyRefreshed(string issuer, AuthResult result) => Safely(() =>
    {
        var issuerLabel = Known(_issuers, issuer);
        _keyRefreshes.Add(1, new("issuer", issuerLabel), new("result", result.ToString()));
        if (result == AuthResult.Failure)
        {
            LogKeyRefreshFailed(issuerLabel);
        }
    });

    /// <summary>An outbound token was acquired for a named client, or the acquisition failed.</summary>
    public void OutboundToken(string client, string mode, AuthResult result, TimeSpan duration) => Safely(() =>
    {
        var clientLabel = Known(_clients, client);
        var modeLabel = OutboundModes.FirstOrDefault(m => string.Equals(m, mode, StringComparison.OrdinalIgnoreCase)) ?? AuthTelemetryNames.Unknown;
        _outboundTokens.Add(1, new("client", clientLabel), new("mode", modeLabel), new("result", result.ToString()));
        _outboundTokenDuration.Record(duration.TotalMilliseconds, new KeyValuePair<string, object?>("client", clientLabel));
        if (result == AuthResult.Failure)
        {
            LogOutboundTokenFailed(clientLabel, modeLabel);
        }
    });

    /// <summary>The delegation resolver was called.</summary>
    public void DelegationCall(AuthResult result, TimeSpan duration) => Safely(() =>
    {
        _delegationCalls.Add(1, new KeyValuePair<string, object?>("result", result.ToString()));
        _delegationDuration.Record(duration.TotalMilliseconds, new KeyValuePair<string, object?>("result", result.ToString()));
    });

    public void Dispose()
    {
        _activitySource.Dispose();
        _meter.Dispose();
    }

    private static string Known(HashSet<string> names, string? name) =>
        name is not null && names.TryGetValue(name, out var configured) ? configured : AuthTelemetryNames.Unknown;

    private static string? TraceId() => Activity.Current?.TraceId.ToString();

    private static void Safely(Action emit)
    {
        try
        {
            emit();
        }
#pragma warning disable CA1031 // Telemetry must never change the caller's result (SPEC-AUTH-014 section 15).
        catch (Exception)
#pragma warning restore CA1031
        {
            // Dropped on purpose: no telemetry path may fail a request.
        }
    }

    [LoggerMessage(EventId = 1001, EventName = "AuthRefused", Level = LogLevel.Warning,
        Message = "Request refused: {Outcome} ({Reason}), permission {Permission}, subject {SubjectId}, client {ClientId}, token {TokenIdHash}, correlation {CorrelationId}, trace {TraceId}")]
    private partial void LogRefused(AuthOutcome outcome, string reason, string? permission, string? subjectId, string? clientId, string? tokenIdHash, string? correlationId, string? traceId);

    [LoggerMessage(EventId = 1002, EventName = "AuthTokenValidated", Level = LogLevel.Information,
        Message = "Token validated: issuer {Issuer}, subject {SubjectId}, client {ClientId}, token {TokenIdHash}, trace {TraceId}")]
    private partial void LogValidated(string issuer, string? subjectId, string? clientId, string? tokenIdHash, string? traceId);

    [LoggerMessage(EventId = 1003, EventName = "AuthKeyRefreshFailed", Level = LogLevel.Warning,
        Message = "Signing key refresh failed for issuer {Issuer}")]
    private partial void LogKeyRefreshFailed(string issuer);

    [LoggerMessage(EventId = 1004, EventName = "AuthOutboundTokenFailed", Level = LogLevel.Warning,
        Message = "Outbound token failed for client {Client}, mode {Mode}")]
    private partial void LogOutboundTokenFailed(string client, string mode);
}
