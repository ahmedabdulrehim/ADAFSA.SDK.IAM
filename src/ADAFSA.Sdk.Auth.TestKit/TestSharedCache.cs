using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Distributed;

namespace ADAFSA.Sdk.Auth.TestKit;

/// <summary>
/// An in-memory shared cache for tests (TASK-079). It honours absolute expiry on the given clock
/// and can simulate an outage, in which every call throws.
/// </summary>
public sealed class TestSharedCache(TimeProvider? timeProvider = null) : IDistributedCache
{
    private readonly ConcurrentDictionary<string, (byte[] Value, DateTimeOffset? Expires)> _entries = new(StringComparer.Ordinal);
    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    /// <summary>When <see langword="true"/>, every call throws <see cref="InvalidOperationException"/>.</summary>
    public bool Outage { get; set; }

    /// <summary>Keys that are stored and not expired.</summary>
    public IReadOnlyCollection<string> Keys => _entries.Where(e => !Expired(e.Value.Expires)).Select(e => e.Key).ToArray();

    /// <inheritdoc/>
    public byte[]? Get(string key)
    {
        ThrowIfOutage();
        return _entries.TryGetValue(key, out var entry) && !Expired(entry.Expires) ? entry.Value : null;
    }

    /// <inheritdoc/>
    public Task<byte[]?> GetAsync(string key, CancellationToken token = default) => Task.FromResult(Get(key));

    /// <inheritdoc/>
    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ThrowIfOutage();
        var expires = options.AbsoluteExpiration
            ?? (options.AbsoluteExpirationRelativeToNow is { } relative ? _time.GetUtcNow() + relative : null);
        _entries[key] = (value, expires);
    }

    /// <inheritdoc/>
    public Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
    {
        Set(key, value, options);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void Refresh(string key) => ThrowIfOutage();

    /// <inheritdoc/>
    public Task RefreshAsync(string key, CancellationToken token = default)
    {
        Refresh(key);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void Remove(string key)
    {
        ThrowIfOutage();
        _entries.TryRemove(key, out _);
    }

    /// <inheritdoc/>
    public Task RemoveAsync(string key, CancellationToken token = default)
    {
        Remove(key);
        return Task.CompletedTask;
    }

    private bool Expired(DateTimeOffset? expires) => expires is { } at && at <= _time.GetUtcNow();

    private void ThrowIfOutage()
    {
        if (Outage)
        {
            throw new InvalidOperationException("The test shared cache is unavailable.");
        }
    }
}
