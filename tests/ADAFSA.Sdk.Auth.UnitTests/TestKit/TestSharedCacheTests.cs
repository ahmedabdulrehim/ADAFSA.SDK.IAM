using ADAFSA.Sdk.Auth.TestKit;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.TestKit;

public sealed class TestSharedCacheTests
{
    private readonly FakeTimeProvider _time = new();

    [Fact]
    public async Task Entries_expire_on_the_given_clock()
    {
        var cache = new TestSharedCache(_time);
        await cache.SetAsync("relative", [1], new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60) });
        await cache.SetAsync("absolute", [2], new DistributedCacheEntryOptions { AbsoluteExpiration = _time.GetUtcNow().AddSeconds(30) });
        await cache.SetAsync("forever", [3], new DistributedCacheEntryOptions());

        _time.Advance(TimeSpan.FromSeconds(31));

        Assert.Equal([1], await cache.GetAsync("relative"));
        Assert.Null(await cache.GetAsync("absolute"));
        Assert.Equal(["forever", "relative"], cache.Keys.Order());
        _time.Advance(TimeSpan.FromSeconds(30));
        Assert.Null(await cache.GetAsync("relative"));
    }

    [Fact]
    public async Task Outage_makes_every_call_throw_until_it_ends()
    {
        var cache = new TestSharedCache(_time);
        await cache.SetAsync("k", [1], new DistributedCacheEntryOptions());
        cache.Outage = true;

        await Assert.ThrowsAsync<InvalidOperationException>(() => cache.GetAsync("k"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => cache.SetAsync("k", [2], new DistributedCacheEntryOptions()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => cache.RemoveAsync("k"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => cache.RefreshAsync("k"));

        cache.Outage = false;
        Assert.Equal([1], await cache.GetAsync("k"));
        await cache.RemoveAsync("k");
        Assert.Empty(cache.Keys);
    }
}
