using System.Collections.Concurrent;
using ADAFSA.Sdk.Auth.Configuration;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace ADAFSA.Sdk.Auth.Resilience;

/// <summary>The remote dependencies of the SDK (SPEC-AUTH-013).</summary>
internal enum AuthDependency
{
    /// <summary>OpenID Connect metadata and keys of an issuer.</summary>
    Metadata,

    /// <summary>Token endpoint of an outbound client.</summary>
    TokenEndpoint,

    /// <summary>The delegation resolver.</summary>
    Resolver,
}

/// <summary>
/// One resilience pipeline per dependency and name (issuer, outbound client), built from
/// <c>Auth:Resilience</c> (FR-035). Each name has its own circuit, so one failing issuer does not
/// open the circuit of another. A value that is not configured leaves its strategy out (OQ-25).
/// </summary>
internal sealed class AuthResiliencePipelines(AuthOptions options, TimeProvider timeProvider)
{
    private readonly ConcurrentDictionary<(AuthDependency Dependency, string Name), ResiliencePipeline> _pipelines = new();

    /// <summary>The pipeline for calls to <paramref name="dependency"/> on behalf of <paramref name="name"/>.</summary>
    /// <param name="dependency">The dependency.</param>
    /// <param name="name">Configured issuer or client name; the resolver has one pipeline, so any constant.</param>
    public ResiliencePipeline For(AuthDependency dependency, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return _pipelines.GetOrAdd((dependency, name.ToUpperInvariant()), key => Build(key.Dependency));
    }

    private ResiliencePipeline Build(AuthDependency dependency)
    {
        var values = dependency switch
        {
            AuthDependency.Metadata => options.Resilience.Metadata,
            AuthDependency.TokenEndpoint => options.Resilience.TokenEndpoint,
            _ => options.Resilience.Resolver,
        };
        var builder = new ResiliencePipelineBuilder { TimeProvider = timeProvider };

        if (dependency == AuthDependency.Resolver && values.MaxParallelCalls is { } parallel)
        {
            builder.AddConcurrencyLimiter(parallel, queueLimit: 0);
        }

        if (values.Retries is > 0 and var retries)
        {
            builder.AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = args => ValueTask.FromResult(IsFailure(args.Outcome.Exception)),
                MaxRetryAttempts = retries,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
            });
        }

        if (values is { BreakerFailureRatio: { } ratio, BreakSeconds: { } breakSeconds })
        {
            builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = args => ValueTask.FromResult(IsFailure(args.Outcome.Exception)),
                FailureRatio = ratio,
                BreakDuration = TimeSpan.FromSeconds(breakSeconds),
            });
        }

        if (values.TimeoutSeconds is { } timeout)
        {
            builder.AddTimeout(TimeSpan.FromSeconds(timeout));
        }

        return builder.Build();
    }

    /// <summary>A cancelled call is the caller's choice, not a failure of the dependency.</summary>
    private static bool IsFailure(Exception? exception) => exception is not null and not OperationCanceledException;
}
