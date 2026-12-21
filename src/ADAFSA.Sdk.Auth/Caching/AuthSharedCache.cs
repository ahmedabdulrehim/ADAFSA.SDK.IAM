using System.Globalization;
using System.Text;
using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.Extensions.Caching.Distributed;

namespace ADAFSA.Sdk.Auth.Caching;

/// <summary>Key of a delegation grant (DP-11): subject, acting-for party and permission.</summary>
internal readonly record struct GrantKey(string SubjectId, string ActingForType, string ActingForId, string Permission);

/// <summary>Result of a read. <see cref="Unavailable"/> never means "allowed".</summary>
internal enum CacheStatus
{
    Miss,
    Hit,
    Unavailable,
}

/// <summary>A read from the shared cache.</summary>
internal readonly record struct CacheRead<T>(CacheStatus Status, T Value = default!)
    where T : struct;

/// <summary>
/// The only path to the shared cache (FR-046, SPEC-AUTH-013). Typed methods for grants,
/// revoked-grant markers, revocation times and the event lag; no general write. Errors are
/// reported as <see cref="CacheStatus.Unavailable"/> or <see langword="false"/>, never thrown,
/// so the caller decides; a cache error never grants access.
/// </summary>
internal sealed class AuthSharedCache(IDistributedCache cache, TimeProvider timeProvider)
{
    private const string Prefix = "udp:auth:";

    /// <summary>End of validity of a cached positive grant.</summary>
    public Task<CacheRead<DateTimeOffset>> GetGrantAsync(GrantKey key, CancellationToken cancellationToken) =>
        ReadTimeAsync(GrantKeyText("grant", key), cancellationToken);

    /// <summary>Caches a positive grant until the earlier of <paramref name="validUntil"/> and now plus <paramref name="maxAge"/> (DP-11).</summary>
    public Task<bool> SetGrantAsync(GrantKey key, DateTimeOffset validUntil, TimeSpan maxAge, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var expires = validUntil < now + maxAge ? validUntil : now + maxAge;
        return expires <= now
            ? Task.FromResult(false)
            : WriteAsync(GrantKeyText("grant", key), Encode(validUntil.ToUnixTimeMilliseconds()), expires, cancellationToken);
    }

    /// <summary>Marks a grant as revoked for <paramref name="lifetime"/> (DP-11).</summary>
    public Task<bool> SetRevokedMarkerAsync(GrantKey key, TimeSpan lifetime, CancellationToken cancellationToken) =>
        WriteAsync(GrantKeyText("revoked-grant", key), Encode(1), timeProvider.GetUtcNow() + lifetime, cancellationToken);

    /// <summary>Whether a revoked-grant marker exists: <see cref="CacheStatus.Hit"/> means revoked.</summary>
    public async Task<CacheRead<bool>> IsRevokedAsync(GrantKey key, CancellationToken cancellationToken)
    {
        var read = await ReadAsync(GrantKeyText("revoked-grant", key), cancellationToken).ConfigureAwait(false);
        return new(read.Status, read.Status == CacheStatus.Hit);
    }

    /// <summary>The latest revocation time of a subject.</summary>
    public Task<CacheRead<DateTimeOffset>> GetRevocationTimeAsync(string subjectId, CancellationToken cancellationToken) =>
        ReadTimeAsync(Key("revocation", subjectId), cancellationToken);

    /// <summary>Stores a revocation time for <paramref name="keepFor"/>; an earlier time never replaces a later one (DP-09).</summary>
    public async Task<bool> SetRevocationTimeAsync(string subjectId, DateTimeOffset revokedAt, TimeSpan keepFor, CancellationToken cancellationToken)
    {
        var key = Key("revocation", subjectId);
        var current = await ReadTimeAsync(key, cancellationToken).ConfigureAwait(false);
        if (current.Status == CacheStatus.Unavailable || (current.Status == CacheStatus.Hit && current.Value >= revokedAt))
        {
            return current.Status == CacheStatus.Hit;
        }

        return await WriteAsync(key, Encode(revokedAt.ToUnixTimeMilliseconds()), timeProvider.GetUtcNow() + keepFor, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The last measured lag of revocation events.</summary>
    public async Task<CacheRead<TimeSpan>> GetEventLagAsync(CancellationToken cancellationToken)
    {
        var read = await ReadAsync(Prefix + "event-lag", cancellationToken).ConfigureAwait(false);
        return new(read.Status, TimeSpan.FromMilliseconds(read.Value));
    }

    /// <summary>Stores the lag of revocation events for <paramref name="keepFor"/>.</summary>
    public Task<bool> SetEventLagAsync(TimeSpan lag, TimeSpan keepFor, CancellationToken cancellationToken) =>
        WriteAsync(Prefix + "event-lag", Encode((long)lag.TotalMilliseconds), timeProvider.GetUtcNow() + keepFor, cancellationToken);

    private async Task<CacheRead<DateTimeOffset>> ReadTimeAsync(string key, CancellationToken cancellationToken)
    {
        var read = await ReadAsync(key, cancellationToken).ConfigureAwait(false);
        return new(read.Status, DateTimeOffset.FromUnixTimeMilliseconds(read.Value));
    }

    private async Task<CacheRead<long>> ReadAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var bytes = await cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
            return bytes is null ? new(CacheStatus.Miss)
                : long.TryParse(Encoding.UTF8.GetString(bytes), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? new(CacheStatus.Hit, value)
                : new(CacheStatus.Unavailable);
        }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            return new(CacheStatus.Unavailable);
        }
    }

    private async Task<bool> WriteAsync(string key, byte[] value, DateTimeOffset expires, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetAsync(key, value, new DistributedCacheEntryOptions { AbsoluteExpiration = expires }, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (Exception error) when (error is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    private static byte[] Encode(long value) => Encoding.UTF8.GetBytes(value.ToString(CultureInfo.InvariantCulture));

    private static string GrantKeyText(string kind, GrantKey key) =>
        Key(kind, key.SubjectId, key.ActingForType, key.ActingForId, key.Permission);

    /// <summary>Escaped parts, so no value can forge another key. Token-shaped parts are refused.</summary>
    private static string Key(string kind, params string[] parts)
    {
        foreach (var part in parts)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(part);
            if (TelemetryIdentity.LooksLikeToken(part))
            {
                throw new ArgumentException("A cache key part must not be a token.", nameof(parts));
            }
        }

        return Prefix + kind + ":" + string.Join(':', parts.Select(Uri.EscapeDataString));
    }
}
