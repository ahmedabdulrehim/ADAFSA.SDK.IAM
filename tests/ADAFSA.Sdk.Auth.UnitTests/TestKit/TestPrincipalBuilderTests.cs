using ADAFSA.Sdk.Auth.TestKit;
using Microsoft.IdentityModel.JsonWebTokens;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.TestKit;

public sealed class TestPrincipalBuilderTests : IDisposable
{
    private readonly TestIssuer _issuer = UdpAuthTestKit.CreateIssuer();

    public void Dispose() => _issuer.Dispose();

    [Fact]
    public void Default_principal_is_a_signed_in_workforce_user()
    {
        var principal = _issuer.Principal().Build();

        Assert.True(principal.Identity!.IsAuthenticated);
        Assert.Equal(TestPrincipalBuilder.AuthenticationType, principal.Identity.AuthenticationType);
        Assert.Equal(principal.FindFirst("oid")!.Value, principal.Identity.Name);
        Assert.Equal(_issuer.Authority.AbsoluteUri, principal.FindFirst("iss")!.Value);
        Assert.Equal(TestTokenBuilder.DefaultAudience, principal.FindFirst("aud")!.Value);
        Assert.All(principal.Claims, c => Assert.Equal(_issuer.Authority.AbsoluteUri, c.Issuer));
    }

    [Fact]
    public void Options_give_the_same_claims_as_the_token()
    {
        var principal = _issuer.Principal()
            .WithSubject("s-1").WithTenant("t-1").WithClient("c-1")
            .WithRoles("Orders.Read", "Orders.Approve").WithScopes("orders.read")
            .WithAssurance("Verified").WithOrgUnit("finance").WithClaim("extension_pool", "staff").Build();

        Assert.Equal("s-1", principal.Identity!.Name);
        Assert.Equal(("t-1", "c-1", "finance", "staff"), (principal.FindFirst("tid")!.Value, principal.FindFirst("azp")!.Value, principal.FindFirst("orgUnit")!.Value, principal.FindFirst("extension_pool")!.Value));
        Assert.True(principal.IsInRole("Orders.Approve"));
        Assert.Equal(["Orders.Read", "Orders.Approve"], principal.FindAll("roles").Select(c => c.Value));
        Assert.Equal("orders.read", principal.FindFirst("scp")!.Value);
        Assert.Equal(["pwd", "mfa"], principal.FindAll("amr").Select(c => c.Value));
    }

    [Fact]
    public void Principal_and_token_carry_the_same_claim_types()
    {
        var token = new JsonWebToken(_issuer.Token().For(TestCallerType.CustomerUser).WithAssurance("High").Build());
        var principal = _issuer.Principal().For(TestCallerType.CustomerUser).WithAssurance("High").Build();

        var times = new[] { "iat", "nbf", "exp" };
        Assert.Equal(token.Claims.Select(c => c.Type).Except(times).Order(), principal.Claims.Select(c => c.Type).Order());
        Assert.Equal("high", principal.FindFirst("acr")!.Value);
    }

    [Fact]
    public void Service_principal_has_application_claims_only()
    {
        var principal = _issuer.Principal().For(TestCallerType.Service).WithRoles("Payments.Write").Build();

        Assert.Equal("app", principal.FindFirst("idtyp")!.Value);
        Assert.Null(principal.FindFirst("scp"));
        Assert.True(principal.IsInRole("Payments.Write"));
    }

    [Fact]
    public void Impossible_combinations_are_refused()
    {
        Assert.Throws<InvalidOperationException>(() => _issuer.Principal().For(TestCallerType.ExternalSystem).WithScopes("x").Build());
        Assert.Throws<InvalidOperationException>(() => _issuer.Principal().For(TestCallerType.Service).WithOrgUnit("x").Build());
    }
}
