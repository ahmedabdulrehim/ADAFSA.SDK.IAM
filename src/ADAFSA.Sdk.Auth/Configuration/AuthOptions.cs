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

    /// <summary>Allowed difference between the clocks of issuer and service, in minutes. Default 5; 0 is allowed.</summary>
    public int ClockSkewMinutes { get; set; } = 5;

    /// <summary>Allowed token signing algorithms. Default <c>RS256</c> when none is configured.</summary>
    public IList<string> AllowedAlgorithms { get; } = new List<string>();

    /// <summary>Signing key settings.</summary>
    public KeyOptions Keys { get; } = new();
}
