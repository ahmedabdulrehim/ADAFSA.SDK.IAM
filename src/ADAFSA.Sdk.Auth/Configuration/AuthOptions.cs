namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// Settings of the <c>Auth</c> configuration section (SRS 14.2, SPEC-AUTH-002 section 11).
/// Values are read once at start-up (OQ-24 interim rule).
/// </summary>
public sealed class AuthOptions
{
    /// <summary>The configuration section that holds the settings.</summary>
    public const string SectionName = "Auth";

    /// <summary>Default allowed signing algorithm.</summary>
    public const string DefaultAlgorithm = "RS256";

    /// <summary>Trusted issuers, keyed by issuer name (<c>Auth:Issuers:&lt;name&gt;</c>, DP-30). Required.</summary>
    public IDictionary<string, IssuerOptions> Issuers { get; } = new Dictionary<string, IssuerOptions>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Additional claims mapping profiles, keyed by profile name. The built-in profiles need no entry.</summary>
    public IDictionary<string, ClaimsMappingProfileOptions> ClaimsMapping { get; } = new Dictionary<string, ClaimsMappingProfileOptions>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Allowed difference between the clocks of issuer and service, in minutes. Default 5; 0 is allowed.</summary>
    public int ClockSkewMinutes { get; set; } = 5;

    /// <summary>Allowed token signing algorithms. Default <c>RS256</c> when none is configured.</summary>
    public IList<string> AllowedAlgorithms { get; } = new List<string>();

    /// <summary>Signing key settings.</summary>
    public KeyOptions Keys { get; } = new();

    /// <summary>Assurance settings.</summary>
    public AssuranceOptions Assurance { get; } = new();

    /// <summary>Named outbound clients, keyed by client name.</summary>
    public IDictionary<string, OutboundClientOptions> Outbound { get; } = new Dictionary<string, OutboundClientOptions>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Delegation ("acting for") settings.</summary>
    public DelegationOptions Delegation { get; } = new();

    /// <summary>Settings for end-users asserted by trusted clients.</summary>
    public AssertedUserOptions AssertedUser { get; } = new();

    /// <summary>Token revocation settings.</summary>
    public RevocationOptions Revocation { get; } = new();

    /// <summary>Resilience settings for remote calls.</summary>
    public ResilienceOptions Resilience { get; } = new();

    /// <summary>Performance target, used by the performance test only.</summary>
    public PerformanceOptions Performance { get; } = new();

    /// <summary>Logging settings.</summary>
    public LoggingOptions Logging { get; } = new();

    /// <summary>
    /// The test kit issuer. DEV and TEST only; the environment guard refuses any content of
    /// this section elsewhere. <see langword="null"/> when not configured.
    /// </summary>
    public TestIssuerOptions? TestIssuer { get; set; }
}
