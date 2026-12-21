using ADAFSA.Sdk.Auth.TestKit;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.TestKit;

public sealed class TestTokenBuilderTests : IDisposable
{
    private readonly TestIssuer _issuer = UdpAuthTestKit.CreateIssuer();

    public void Dispose() => _issuer.Dispose();

    /// <summary>Checks a token as a relying party does: published keys, issuer, audience, lifetime, RS256.</summary>
    private async Task<TokenValidationResult> Validate(string token)
    {
        var retriever = new HttpDocumentRetriever(new HttpClient(_issuer.Handler, disposeHandler: false));
        var metadata = await new ConfigurationManager<OpenIdConnectConfiguration>(_issuer.MetadataAddress.AbsoluteUri, new OpenIdConnectConfigurationRetriever(), retriever)
            .GetConfigurationAsync(CancellationToken.None);
        return await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = metadata.Issuer,
            ValidAudience = TestTokenBuilder.DefaultAudience,
            IssuerSigningKeys = metadata.SigningKeys,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.Zero,
        });
    }

    private static JsonWebToken Read(string token) => new(token);

    [Fact]
    public async Task Default_token_is_a_valid_workforce_access_token()
    {
        var token = Read(_issuer.Token().Build());

        Assert.True((await Validate(token.EncodedToken)).IsValid);
        Assert.Equal("access_as_user", token.GetClaim("scp").Value);
        Assert.Equal(token.GetClaim("oid").Value, token.Subject);
        Assert.False(token.TryGetClaim("idtyp", out _));
        Assert.Equal(["pwd"], token.Claims.Where(c => c.Type == "amr").Select(c => c.Value));
    }

    [Fact]
    public async Task Every_option_reaches_its_claim()
    {
        var token = Read(_issuer.Token()
            .WithSubject("s-1").WithTenant("t-1").WithClient("c-1").WithIdentityProvider("uaepass")
            .WithRoles("Orders.Read", "Orders.Approve").WithScopes("orders.read").WithAssurance("High")
            .WithOrgUnit("finance").WithClaim("extension_pool", "staff").Build());

        Assert.True((await Validate(token.EncodedToken)).IsValid);
        Assert.Equal(("s-1", "t-1", "c-1", "uaepass"), (token.GetClaim("oid").Value, token.GetClaim("tid").Value, token.GetClaim("azp").Value, token.GetClaim("idp").Value));
        Assert.Equal(["Orders.Read", "Orders.Approve"], token.Claims.Where(c => c.Type == "roles").Select(c => c.Value));
        Assert.Equal("orders.read", token.GetClaim("scp").Value);
        Assert.Contains(token.Claims, c => c.Type == "amr" && c.Value == "fido");
        Assert.Equal("finance", token.GetClaim("orgUnit").Value);
        Assert.Equal("staff", token.GetClaim("extension_pool").Value);
    }

    [Theory]
    [InlineData(TestCallerType.Service)]
    [InlineData(TestCallerType.ExternalSystem)]
    public async Task Application_tokens_carry_roles_and_no_user_claims(TestCallerType type)
    {
        var token = Read(_issuer.Token().For(type).WithRoles("Payments.Write").Build());

        Assert.True((await Validate(token.EncodedToken)).IsValid);
        Assert.Equal("app", token.GetClaim("idtyp").Value);
        Assert.False(token.TryGetClaim("scp", out _));
        Assert.False(token.TryGetClaim("amr", out _));
    }

    [Fact]
    public void Customer_tokens_carry_the_level_as_acr()
    {
        var token = Read(_issuer.Token().For(TestCallerType.CustomerUser).WithAssurance("Verified").Build());

        Assert.Equal("verified", token.GetClaim("acr").Value);
    }

    public static TheoryData<string, Func<TestTokenBuilder, TestTokenBuilder>, Type> BrokenTokens() => new()
    {
        { "lifetime", b => b.Expired(), typeof(SecurityTokenExpiredException) },
        { "lifetime", b => b.NotYetValid(), typeof(SecurityTokenNotYetValidException) },
        { "audience", b => b.WithAudience("api://other"), typeof(SecurityTokenInvalidAudienceException) },
        { "issuer", b => b.WithIssuer("https://other-issuer.invalid/"), typeof(SecurityTokenInvalidIssuerException) },
        { "signature", b => b.SignedWithUnknownKey(), typeof(SecurityTokenSignatureKeyNotFoundException) },
        // IdentityModel 8 reports a refused algorithm as a signature failure; see PR-019 note.
        { "algorithm", b => b.SignedWith(SecurityAlgorithms.RsaSha512), typeof(SecurityTokenInvalidSignatureException) },
        { "token_type", b => b.AsIdToken(), typeof(SecurityTokenInvalidAudienceException) },
    };

    [Theory]
    [MemberData(nameof(BrokenTokens))]
    public async Task Broken_variants_fail_for_their_reason(string reason, Func<TestTokenBuilder, TestTokenBuilder> breakIt, Type expected)
    {
        var result = await Validate(breakIt(_issuer.Token()).Build());

        Assert.False(result.IsValid, reason);
        Assert.IsType(expected, result.Exception);
    }

    [Fact]
    public void Algorithm_variant_names_the_other_algorithm_in_the_header()
    {
        Assert.Equal(SecurityAlgorithms.RsaSha512, Read(_issuer.Token().SignedWith(SecurityAlgorithms.RsaSha512).Build()).Alg);
    }

    [Fact]
    public void Id_token_has_a_nonce_and_no_permissions()
    {
        var token = Read(_issuer.Token().WithRoles("A").AsIdToken().Build());

        Assert.True(token.TryGetClaim("nonce", out _));
        Assert.False(token.TryGetClaim("roles", out _));
        Assert.False(token.TryGetClaim("scp", out _));
    }

    [Fact]
    public async Task Missing_claim_and_issue_time_cover_mapping_and_revoked()
    {
        var issuedAt = DateTimeOffset.UtcNow.AddMinutes(-10);
        var token = Read(_issuer.Token().WithoutClaim("oid").IssuedAt(issuedAt).Build());

        Assert.True((await Validate(token.EncodedToken)).IsValid);
        Assert.False(token.TryGetClaim("oid", out _));
        Assert.Equal(issuedAt.ToUnixTimeSeconds(), new DateTimeOffset(token.IssuedAt).ToUnixTimeSeconds());
    }

    [Fact]
    public async Task Token_signed_before_rollover_stays_valid_while_the_old_key_is_published()
    {
        var before = _issuer.Token().Build();
        _issuer.RollKeys();

        Assert.True((await Validate(before)).IsValid);
        Assert.True((await Validate(_issuer.Token().Build())).IsValid);
    }

    [Fact]
    public void Impossible_combinations_are_refused()
    {
        Assert.Throws<InvalidOperationException>(() => _issuer.Token().For(TestCallerType.Service).WithScopes("x").Build());
        Assert.Throws<InvalidOperationException>(() => _issuer.Token().For(TestCallerType.Service).WithAssurance("High").Build());
        Assert.Throws<InvalidOperationException>(() => _issuer.Token().For(TestCallerType.CustomerUser).WithOrgUnit("x").Build());
        Assert.Throws<ArgumentException>(() => _issuer.Token().WithAssurance("Gold"));
    }
}
