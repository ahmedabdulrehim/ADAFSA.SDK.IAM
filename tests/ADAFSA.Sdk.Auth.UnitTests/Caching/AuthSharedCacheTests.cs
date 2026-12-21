using System.Reflection;
using ADAFSA.Sdk.Auth.Caching;
using ADAFSA.Sdk.Auth.TestKit;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Caching;

public sealed class AuthSharedCacheTests
{
    private static readonly GrantKey Grant = new("subject-1", "company", "C-42", "orders.approve");
    private readonly FakeTimeProvider _time = new();
    private readonly TestSharedCache _store;
    private readonly AuthSharedCache _cache;

    public AuthSharedCacheTests()
    {
        _store = new TestSharedCache(_time);
        _cache = new AuthSharedCache(_store, _time);
    }

    [Fact]
    public async Task Grant_is_kept_until_the_earlier_of_cache_time_and_validity()
    {
        var validUntil = _time.GetUtcNow().AddSeconds(30);

        Assert.True(await _cache.SetGrantAsync(Grant, validUntil, TimeSpan.FromSeconds(60), default));
        var read = await _cache.GetGrantAsync(Grant, default);
        Assert.Equal((CacheStatus.Hit, validUntil.ToUnixTimeMilliseconds()), (read.Status, read.Value.ToUnixTimeMilliseconds()));

        _time.Advance(TimeSpan.FromSeconds(31));
        Assert.Equal(CacheStatus.Miss, (await _cache.GetGrantAsync(Grant, default)).Status);
        Assert.False(await _cache.SetGrantAsync(Grant, _time.GetUtcNow(), TimeSpan.FromSeconds(60), default));
    }

    [Fact]
    public async Task Revoked_marker_is_found_until_it_expires()
    {
        Assert.Equal(new CacheRead<bool>(CacheStatus.Miss, false), await _cache.IsRevokedAsync(Grant, default));

        await _cache.SetRevokedMarkerAsync(Grant, TimeSpan.FromSeconds(90), default);

        Assert.Equal(new CacheRead<bool>(CacheStatus.Hit, true), await _cache.IsRevokedAsync(Grant, default));
        Assert.Equal(CacheStatus.Miss, (await _cache.GetGrantAsync(Grant, default)).Status);
        _time.Advance(TimeSpan.FromSeconds(91));
        Assert.Equal(CacheStatus.Miss, (await _cache.IsRevokedAsync(Grant, default)).Status);
    }

    [Fact]
    public async Task Revocation_time_keeps_the_latest()
    {
        var later = _time.GetUtcNow();
        var earlier = later.AddMinutes(-5);

        Assert.True(await _cache.SetRevocationTimeAsync("subject-1", later, TimeSpan.FromHours(1), default));
        Assert.True(await _cache.SetRevocationTimeAsync("subject-1", earlier, TimeSpan.FromHours(1), default));

        Assert.Equal(later.ToUnixTimeMilliseconds(), (await _cache.GetRevocationTimeAsync("subject-1", default)).Value.ToUnixTimeMilliseconds());
        Assert.Equal(CacheStatus.Miss, (await _cache.GetRevocationTimeAsync("subject-2", default)).Status);
    }

    [Fact]
    public async Task Event_lag_round_trips()
    {
        await _cache.SetEventLagAsync(TimeSpan.FromSeconds(12), TimeSpan.FromMinutes(5), default);

        Assert.Equal(new CacheRead<TimeSpan>(CacheStatus.Hit, TimeSpan.FromSeconds(12)), await _cache.GetEventLagAsync(default));
    }

    [Fact]
    public async Task Cache_errors_are_reported_as_unavailable_and_never_as_a_hit()
    {
        await _cache.SetRevokedMarkerAsync(Grant, TimeSpan.FromMinutes(1), default);
        _store.Outage = true;

        Assert.Equal(CacheStatus.Unavailable, (await _cache.GetGrantAsync(Grant, default)).Status);
        Assert.Equal(new CacheRead<bool>(CacheStatus.Unavailable, false), await _cache.IsRevokedAsync(Grant, default));
        Assert.Equal(CacheStatus.Unavailable, (await _cache.GetRevocationTimeAsync("subject-1", default)).Status);
        Assert.Equal(CacheStatus.Unavailable, (await _cache.GetEventLagAsync(default)).Status);
        Assert.False(await _cache.SetGrantAsync(Grant, _time.GetUtcNow().AddMinutes(1), TimeSpan.FromMinutes(1), default));
        Assert.False(await _cache.SetRevocationTimeAsync("subject-1", _time.GetUtcNow(), TimeSpan.FromHours(1), default));
        Assert.False(await _cache.SetEventLagAsync(TimeSpan.Zero, TimeSpan.FromMinutes(1), default));
    }

    [Fact]
    public async Task Key_parts_are_escaped_so_one_key_cannot_forge_another()
    {
        await _cache.SetRevokedMarkerAsync(new GrantKey("a:b", "c", "d", "e"), TimeSpan.FromMinutes(1), default);

        Assert.Equal(CacheStatus.Miss, (await _cache.IsRevokedAsync(new GrantKey("a", "b:c", "d", "e"), default)).Status);
        Assert.All(_store.Keys, k => Assert.StartsWith("udp:auth:", k, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("eyJhbGciOiJSUzI1NiJ9.eyJzdWIiOiIxIn0.c2ln")]
    [InlineData(" ")]
    public async Task Token_shaped_or_empty_key_parts_are_refused(string subject)
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _cache.GetRevocationTimeAsync(subject, default));
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _cache.SetRevokedMarkerAsync(Grant with { SubjectId = subject }, TimeSpan.FromMinutes(1), default));
        Assert.Empty(_store.Keys);
    }

    [Fact]
    public void Interface_takes_no_free_value_that_could_carry_a_token()
    {
        var parameters = typeof(AuthSharedCache).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .SelectMany(m => m.GetParameters());

        Assert.All(parameters, p => Assert.True(
            p.ParameterType != typeof(string) && p.ParameterType != typeof(byte[]) && p.ParameterType != typeof(object) || p.Name == "subjectId",
            $"{p.Member.Name}({p.Name})"));
    }
}
