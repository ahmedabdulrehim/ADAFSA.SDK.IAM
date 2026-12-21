namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>Assurance settings (<c>Auth:Assurance</c>).</summary>
public sealed class AssuranceOptions
{
    /// <summary>Minimum assurance level per permission name. Default empty.</summary>
    public IDictionary<string, string> MinimumByPermission { get; } = new Dictionary<string, string>(StringComparer.Ordinal);
}

/// <summary>One named outbound client (<c>Auth:Outbound:&lt;client&gt;</c>).</summary>
public sealed class OutboundClientOptions
{
    /// <summary>
    /// <c>Workload</c>, <c>OnBehalfOf</c> or <c>Forward</c>. Unset: on-behalf-of in user context,
    /// otherwise workload; an external client gets no UDP token (DP-13).
    /// </summary>
    public string? Mode { get; set; }

    /// <summary>Audience of the downstream service.</summary>
    public string? Audience { get; set; }

    /// <summary>Whether the downstream system is outside UDP. Default <see langword="false"/>.</summary>
    public bool External { get; set; }
}

/// <summary>Delegation settings (<c>Auth:Delegation</c>).</summary>
public sealed class DelegationOptions
{
    /// <summary>Default header that names the represented party.</summary>
    public const string DefaultHeaderName = "X-UDP-Acting-For";

    /// <summary>Whether delegation is checked. Default <see langword="true"/>.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Header that names the represented party. Default <c>X-UDP-Acting-For</c>.</summary>
    public string HeaderName { get; set; } = DefaultHeaderName;

    /// <summary>Address of the delegation resolver. Required when delegation is enabled.</summary>
    public string? ResolverAddress { get; set; }

    /// <summary>How long a grant is cached, in seconds. Default 60; 0 switches the cache off.</summary>
    public int CacheSeconds { get; set; } = 60;
}

/// <summary>Settings for asserted end-users (<c>Auth:AssertedUser</c>).</summary>
public sealed class AssertedUserOptions
{
    /// <summary>Client identifiers allowed to assert an end-user. Default empty.</summary>
    public IList<string> TrustedClients { get; } = new List<string>();
}

/// <summary>Token revocation settings (<c>Auth:Revocation</c>).</summary>
public sealed class RevocationOptions
{
    /// <summary>Whether revocation events are applied. Default <see langword="true"/>.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Longest accepted delay of revocation data, in seconds. Default 300.</summary>
    public int MaxLagSeconds { get; set; } = 300;
}

/// <summary>Performance target (<c>Auth:Performance</c>).</summary>
public sealed class PerformanceOptions
{
    /// <summary>Target 95th percentile of the SDK's added latency, in milliseconds. Default 2.</summary>
    public int P95Ms { get; set; } = 2;
}

/// <summary>Logging settings (<c>Auth:Logging</c>).</summary>
public sealed class LoggingOptions
{
    /// <summary>
    /// Whether successful decisions are logged. Unset means off. Always off in PROD
    /// (OQ-24 interim rule).
    /// </summary>
    public bool? SuccessEvents { get; set; }
}
