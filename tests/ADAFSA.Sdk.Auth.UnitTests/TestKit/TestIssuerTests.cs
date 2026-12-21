using ADAFSA.Sdk.Auth.TestKit;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.TestKit;

public sealed class TestIssuerTests
{
    private static Task<OpenIdConnectConfiguration> ReadMetadata(TestIssuer issuer)
    {
        var retriever = new HttpDocumentRetriever(new HttpClient(issuer.Handler, disposeHandler: false)) { RequireHttps = true };
        var manager = new ConfigurationManager<OpenIdConnectConfiguration>(issuer.MetadataAddress.AbsoluteUri, new OpenIdConnectConfigurationRetriever(), retriever);
        return manager.GetConfigurationAsync(CancellationToken.None);
    }

    [Fact]
    public async Task Microsoft_metadata_client_reads_the_issuer_and_its_key()
    {
        using var issuer = UdpAuthTestKit.CreateIssuer();

        var metadata = await ReadMetadata(issuer);

        Assert.Equal(UdpAuthTestKit.DefaultAuthority.AbsoluteUri, metadata.Issuer);
        Assert.Equal("https", issuer.MetadataAddress.Scheme);
        Assert.Single(metadata.SigningKeys);
        Assert.Equal(2, issuer.MetadataRequests);
        Assert.Equal("udp-test-issuer", TestIssuer.Name);
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 1)]
    public async Task Key_rollover_publishes_the_new_key(bool keepOldKey, int keys)
    {
        using var issuer = UdpAuthTestKit.CreateIssuer();
        var before = (await ReadMetadata(issuer)).SigningKeys.Single().KeyId;

        issuer.RollKeys(keepOldKey);
        var after = (await ReadMetadata(issuer)).SigningKeys.Select(k => k.KeyId).ToList();

        Assert.Equal(keys, after.Count);
        Assert.Equal(keepOldKey, after.Contains(before));
    }

    [Fact]
    public async Task Outage_makes_metadata_unavailable_and_requests_are_counted()
    {
        using var issuer = UdpAuthTestKit.CreateIssuer();
        issuer.Outage = true;

        await Assert.ThrowsAnyAsync<InvalidOperationException>(() => ReadMetadata(issuer));

        Assert.True(issuer.MetadataRequests >= 1);
        issuer.Outage = false;
        Assert.NotNull(await ReadMetadata(issuer));
    }

    [Fact]
    public async Task Keys_are_created_at_run_time()
    {
        using var first = UdpAuthTestKit.CreateIssuer();
        using var second = UdpAuthTestKit.CreateIssuer(new Uri("https://second-issuer.invalid"));

        var firstKey = (await ReadMetadata(first)).SigningKeys.Single().KeyId;
        var secondMetadata = await ReadMetadata(second);

        Assert.NotEqual(firstKey, secondMetadata.SigningKeys.Single().KeyId);
        Assert.Equal("https://second-issuer.invalid/", secondMetadata.Issuer);
    }

    [Fact]
    public void Issuer_address_must_be_HTTPS()
    {
        Assert.Throws<ArgumentException>(() => UdpAuthTestKit.CreateIssuer(new Uri("http://udp-test-issuer.invalid/")));
    }
}
