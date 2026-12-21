using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using ADAFSA.Sdk.Auth.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ADAFSA.Sdk.Auth.TestKit;

/// <summary>
/// An OpenID Connect issuer inside the test process (SPEC-AUTH-015). It serves metadata and keys
/// through <see cref="Handler"/> at an HTTPS address, creates its keys at run time, and can roll
/// keys over or simulate an outage. Never use it in a production host.
/// </summary>
public sealed class TestIssuer : IDisposable
{
    private readonly List<RsaSecurityKey> _published = [];
    private readonly RsaSecurityKey _unpublished = NewKey();
    private int _metadataRequests;

    internal TestIssuer(Uri authority)
    {
        Authority = authority;
        Handler = new MetadataHandler(this);
        SigningKey = NewKey();
        _published.Add(SigningKey);
    }

    /// <summary>The issuer address; also the <c>iss</c> claim of its tokens.</summary>
    public Uri Authority { get; }

    /// <summary>Name under which the SDK configures this issuer (DP-22).</summary>
    public static string Name => TestIssuerOptions.ReservedName;

    /// <summary>Address of the metadata document.</summary>
    public Uri MetadataAddress => new(Authority, ".well-known/openid-configuration");

    /// <summary>Address of the key set.</summary>
    public Uri KeysAddress => new(Authority, "keys");

    /// <summary>Serves the metadata and key set. Give it to the HTTP client that reads metadata.</summary>
    public HttpMessageHandler Handler { get; }

    /// <summary>When <see langword="true"/>, metadata and keys answer 503.</summary>
    public bool Outage { get; set; }

    /// <summary>Number of metadata and key set requests received.</summary>
    public int MetadataRequests => Volatile.Read(ref _metadataRequests);

    /// <summary>The key that signs new tokens.</summary>
    internal RsaSecurityKey SigningKey { get; private set; }

    /// <summary>A key that is never published, for tokens with a wrong signature.</summary>
    internal RsaSecurityKey UnpublishedKey => _unpublished;

    /// <summary>Starts a token; the defaults give a valid workforce user access token.</summary>
    public TestTokenBuilder Token() => new(this);

    /// <summary>Starts a principal for tests without HTTP, with the claims of a token from this issuer.</summary>
    public TestPrincipalBuilder Principal() => new(this);

    /// <summary>
    /// Starts signing with a new key. The old key stays in the key set when
    /// <paramref name="keepOldKey"/> is <see langword="true"/>; otherwise it is removed.
    /// </summary>
    public void RollKeys(bool keepOldKey = true)
    {
        var next = NewKey();
        if (!keepOldKey)
        {
            _published.Clear();
        }

        _published.Add(next);
        SigningKey = next;
    }

    /// <summary>Releases the keys.</summary>
    public void Dispose()
    {
        foreach (var key in _published.Append(_unpublished))
        {
            key.Rsa.Dispose();
        }

        Handler.Dispose();
    }

    private static RsaSecurityKey NewKey() =>
        new(RSA.Create(2048)) { KeyId = Guid.NewGuid().ToString("N") };

    private string Metadata() => JsonSerializer.Serialize(new Dictionary<string, object>
    {
        ["issuer"] = Authority.ToString(),
        ["jwks_uri"] = KeysAddress.ToString(),
        ["id_token_signing_alg_values_supported"] = new[] { SecurityAlgorithms.RsaSha256 },
    });

    private string Keys() => JsonSerializer.Serialize(new
    {
        keys = _published.Select(k =>
        {
            var p = k.Rsa.ExportParameters(includePrivateParameters: false);
            return new { kty = "RSA", use = "sig", alg = SecurityAlgorithms.RsaSha256, kid = k.KeyId, n = Base64UrlEncoder.Encode(p.Modulus), e = Base64UrlEncoder.Encode(p.Exponent) };
        }).ToArray(),
    });

    private sealed class MetadataHandler(TestIssuer issuer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref issuer._metadataRequests);
            var path = request.RequestUri;
            string? body = path == issuer.MetadataAddress ? issuer.Metadata() : path == issuer.KeysAddress ? issuer.Keys() : null;
            var status = issuer.Outage ? HttpStatusCode.ServiceUnavailable : body is null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
            var response = new HttpResponseMessage(status) { RequestMessage = request };
            if (status == HttpStatusCode.OK)
            {
                response.Content = new StringContent(body!, System.Text.Encoding.UTF8, "application/json");
            }

            return Task.FromResult(response);
        }
    }
}
