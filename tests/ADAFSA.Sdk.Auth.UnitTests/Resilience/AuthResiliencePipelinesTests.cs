using ADAFSA.Sdk.Auth.Configuration;
using ADAFSA.Sdk.Auth.Resilience;
using Microsoft.Extensions.Time.Testing;
using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Resilience;

public sealed class AuthResiliencePipelinesTests
{
    private readonly FakeTimeProvider _time = new();

    private AuthResiliencePipelines Create(Action<ResiliencePipelineOptions> configure, AuthDependency dependency = AuthDependency.Metadata)
    {
        var options = new AuthOptions();
        configure(dependency switch
        {
            AuthDependency.Metadata => options.Resilience.Metadata,
            AuthDependency.TokenEndpoint => options.Resilience.TokenEndpoint,
            _ => options.Resilience.Resolver,
        });
        return new AuthResiliencePipelines(options, _time);
    }

    private static Task Fail(AuthResiliencePipelines pipelines, string issuer, Action? onAttempt = null) =>
        pipelines.For(AuthDependency.Metadata, issuer).ExecuteAsync(_ =>
        {
            onAttempt?.Invoke();
            throw new HttpRequestException("down");
        }).AsTask();

    private static async Task OpenCircuit(AuthResiliencePipelines pipelines, string issuer)
    {
        // Polly's breaker opens after its minimum throughput (100 calls) in the sampling window.
        for (var i = 0; i < 100; i++)
        {
            await Assert.ThrowsAsync<HttpRequestException>(() => Fail(pipelines, issuer));
        }
    }

    [Fact]
    public async Task Circuit_opens_then_half_opens_and_closes_after_recovery()
    {
        var pipelines = Create(o => { o.BreakerFailureRatio = 0.5; o.BreakSeconds = 30; });
        await OpenCircuit(pipelines, "workforce");
        var calls = 0;

        await Assert.ThrowsAsync<BrokenCircuitException>(() => Fail(pipelines, "workforce", () => calls++));
        Assert.Equal(0, calls);

        _time.Advance(TimeSpan.FromSeconds(31));
        var result = await pipelines.For(AuthDependency.Metadata, "workforce").ExecuteAsync(_ => ValueTask.FromResult("recovered"));

        Assert.Equal("recovered", result);
        Assert.Equal("ok", await pipelines.For(AuthDependency.Metadata, "workforce").ExecuteAsync(_ => ValueTask.FromResult("ok")));
    }

    [Fact]
    public async Task One_failing_issuer_does_not_open_the_circuit_of_another()
    {
        var pipelines = Create(o => { o.BreakerFailureRatio = 0.5; o.BreakSeconds = 30; });
        await OpenCircuit(pipelines, "workforce");

        Assert.Equal(1, await pipelines.For(AuthDependency.Metadata, "customer").ExecuteAsync(_ => ValueTask.FromResult(1)));
        Assert.Same(pipelines.For(AuthDependency.Metadata, "workforce"), pipelines.For(AuthDependency.Metadata, "WORKFORCE"));
        Assert.NotSame(pipelines.For(AuthDependency.Metadata, "workforce"), pipelines.For(AuthDependency.TokenEndpoint, "workforce"));
    }

    [Fact]
    public async Task Retries_are_bounded()
    {
        var pipelines = Create(o => o.Retries = 2);
        var attempts = 0;

        var call = Fail(pipelines, "workforce", () => attempts++);
        while (!call.IsCompleted)
        {
            _time.Advance(TimeSpan.FromSeconds(10));
            await Task.Yield();
        }

        await Assert.ThrowsAsync<HttpRequestException>(() => call);
        Assert.Equal(3, attempts);
    }

    [Fact]
    public async Task Slow_call_times_out()
    {
        var pipelines = Create(o => o.TimeoutSeconds = 5);

        var call = pipelines.For(AuthDependency.Metadata, "workforce").ExecuteAsync(async token => await Task.Delay(Timeout.Infinite, token)).AsTask();
        _time.Advance(TimeSpan.FromSeconds(6));

        await Assert.ThrowsAsync<TimeoutRejectedException>(() => call);
    }

    [Fact]
    public async Task Cancelled_calls_are_not_retried_and_do_not_count_as_failures()
    {
        var pipelines = Create(o => { o.Retries = 3; o.BreakerFailureRatio = 0.5; o.BreakSeconds = 30; });
        var attempts = 0;

        for (var i = 0; i < 150; i++)
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pipelines.For(AuthDependency.Metadata, "workforce")
                .ExecuteAsync<int>(_ => { attempts++; throw new OperationCanceledException(); }).AsTask());
        }

        Assert.Equal(150, attempts);
        Assert.Equal(1, await pipelines.For(AuthDependency.Metadata, "workforce").ExecuteAsync(_ => ValueTask.FromResult(1)));
    }

    [Fact]
    public async Task Resolver_pipeline_limits_parallel_calls()
    {
        var pipelines = Create(o => o.MaxParallelCalls = 1, AuthDependency.Resolver);
        var release = new TaskCompletionSource();
        var first = pipelines.For(AuthDependency.Resolver, "resolver").ExecuteAsync(async _ => await release.Task).AsTask();

        await Assert.ThrowsAsync<RateLimiterRejectedException>(() => pipelines.For(AuthDependency.Resolver, "resolver").ExecuteAsync(_ => ValueTask.CompletedTask).AsTask());

        release.SetResult();
        await first;
    }

    [Fact]
    public async Task Unset_values_leave_the_strategies_out()
    {
        var pipelines = Create(_ => { });
        var attempts = 0;

        for (var i = 0; i < 150; i++)
        {
            await Assert.ThrowsAsync<HttpRequestException>(() => Fail(pipelines, "workforce", () => attempts++));
        }

        Assert.Equal(150, attempts);
    }
}
