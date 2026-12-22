namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// Resilience settings (<c>Auth:Resilience</c>, SPEC-AUTH-013, DP-30). The SDK ships no invented
/// defaults: until OQ-25 is answered the policy is <c>Custom</c> and every value is configured.
/// </summary>
public sealed class ResilienceOptions
{
    /// <summary>The only policy until OQ-25 names a platform default.</summary>
    public const string CustomPolicy = "Custom";

    /// <summary>Name of the policy. Default <c>Custom</c>.</summary>
    public string Policy { get; set; } = CustomPolicy;

    /// <summary>Calls to the issuer metadata and key endpoints.</summary>
    public ResiliencePipelineOptions Metadata { get; } = new();

    /// <summary>Calls to the token endpoint (workload and on-behalf-of tokens).</summary>
    public ResiliencePipelineOptions TokenEndpoint { get; } = new();

    /// <summary>Calls to the delegation resolver.</summary>
    public ResiliencePipelineOptions Resolver { get; } = new();
}

/// <summary>Values of one resilience pipeline.</summary>
public sealed class ResiliencePipelineOptions
{
    /// <summary>Timeout of one attempt, in seconds.</summary>
    public int? TimeoutSeconds { get; set; }

    /// <summary>Number of retries after the first attempt.</summary>
    public int? Retries { get; set; }

    /// <summary>Failure ratio, between 0 and 1, that opens the circuit breaker.</summary>
    public double? BreakerFailureRatio { get; set; }

    /// <summary>How long the breaker stays open, in seconds.</summary>
    public int? BreakSeconds { get; set; }

    /// <summary>Most calls at the same time. Used by the resolver pipeline only.</summary>
    public int? MaxParallelCalls { get; set; }
}
