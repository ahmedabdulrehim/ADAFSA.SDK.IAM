namespace ADAFSA.Sdk.Auth.Telemetry;

/// <summary>Names of the meter, spans and metrics (SPEC-AUTH-014 section 11). Dashboards depend on them.</summary>
internal static class AuthTelemetryNames
{
    public const string Source = "ADAFSA.Sdk.Auth";
    public const string Unknown = "unknown";

    public const string Validations = "udp.auth.validations";
    public const string Denials = "udp.auth.denials";
    public const string KeyRefreshes = "udp.auth.key_refreshes";
    public const string OutboundTokens = "udp.auth.outbound_tokens";
    public const string DelegationCalls = "udp.auth.delegation_calls";
    public const string ValidationDuration = "udp.auth.validation_duration";
    public const string OutboundTokenDuration = "udp.auth.outbound_token_duration";
    public const string DelegationDuration = "udp.auth.delegation_duration";

    /// <summary>Every metric name, for checks against the specification.</summary>
    public static readonly string[] Metrics =
    [
        Validations, Denials, KeyRefreshes, OutboundTokens, DelegationCalls,
        ValidationDuration, OutboundTokenDuration, DelegationDuration,
    ];

    public const string ValidationSpan = "udp.auth.validation";
    public const string RevocationSpan = "udp.auth.revocation_check";
    public const string AuthorizationSpan = "udp.auth.authorization";
    public const string DelegationSpan = "udp.auth.delegation_check";
    public const string TokenAcquisitionSpan = "udp.auth.token_acquisition";
}

/// <summary>The refusal outcomes of SPEC-AUTH-005.</summary>
internal enum AuthOutcome
{
    Unauthenticated,
    StepUpRequired,
    Forbidden,
    DelegationDenied,
    DependencyUnavailable,
}

/// <summary>Reason categories. Library exception texts are never recorded, only these (SPEC-AUTH-014 section 12).</summary>
internal enum AuthReason
{
    None,
    MissingToken,
    InvalidToken,
    Expired,
    UntrustedIssuer,
    WrongAudience,
    WrongTokenType,
    KeysUnavailable,
    Revoked,
    PermissionMissing,
    AssuranceTooLow,
    DelegationNotGranted,
    DependencyFailure,
    Unknown,
}

/// <summary>Result label of a counted operation.</summary>
internal enum AuthResult
{
    Success,
    Failure,
}

/// <summary>The spans of SPEC-AUTH-014.</summary>
internal enum AuthSpan
{
    Validation,
    RevocationCheck,
    Authorization,
    DelegationCheck,
    TokenAcquisition,
}
