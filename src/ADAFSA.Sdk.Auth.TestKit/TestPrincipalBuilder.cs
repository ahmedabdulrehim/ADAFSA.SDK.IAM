using System.Collections;
using System.Globalization;
using System.Security.Claims;

namespace ADAFSA.Sdk.Auth.TestKit;

/// <summary>
/// Builds a signed-in <see cref="ClaimsPrincipal"/> for unit tests without HTTP. It carries the
/// same claims as a token from <see cref="TestTokenBuilder"/> with the same options.
/// </summary>
public sealed class TestPrincipalBuilder
{
    /// <summary>Authentication type of the principal's identity.</summary>
    public const string AuthenticationType = "udp-test-issuer";

    private readonly TestTokenBuilder _token;

    internal TestPrincipalBuilder(TestIssuer issuer) => _token = issuer.Token();

    /// <summary>Sets the caller type. Default <see cref="TestCallerType.WorkforceUser"/>.</summary>
    public TestPrincipalBuilder For(TestCallerType type) => Set(_token.For(type));

    /// <summary>Sets the subject (<c>oid</c>).</summary>
    public TestPrincipalBuilder WithSubject(string subjectId) => Set(_token.WithSubject(subjectId));

    /// <summary>Sets the identity tenant (<c>tid</c>).</summary>
    public TestPrincipalBuilder WithTenant(string tenantId) => Set(_token.WithTenant(tenantId));

    /// <summary>Sets the calling client (<c>azp</c>).</summary>
    public TestPrincipalBuilder WithClient(string clientId) => Set(_token.WithClient(clientId));

    /// <summary>Adds roles.</summary>
    public TestPrincipalBuilder WithRoles(params string[] roles) => Set(_token.WithRoles(roles));

    /// <summary>Adds delegated scopes. Users only.</summary>
    public TestPrincipalBuilder WithScopes(params string[] scopes) => Set(_token.WithScopes(scopes));

    /// <summary>Sets the assurance level: <c>Basic</c>, <c>Verified</c> or <c>High</c>. Users only.</summary>
    public TestPrincipalBuilder WithAssurance(string level) => Set(_token.WithAssurance(level));

    /// <summary>Sets the organisational unit. Workforce users only.</summary>
    public TestPrincipalBuilder WithOrgUnit(string orgUnit) => Set(_token.WithOrgUnit(orgUnit));

    /// <summary>Sets any claim.</summary>
    public TestPrincipalBuilder WithClaim(string type, object value) => Set(_token.WithClaim(type, value));

    /// <summary>Creates the principal. Each array value becomes one claim per element.</summary>
    /// <exception cref="InvalidOperationException">The options combine things no real token has.</exception>
    public ClaimsPrincipal Build()
    {
        var (claims, audience) = _token.CreateClaims();
        var issuer = _token.IssuerValue;
        var identity = new ClaimsIdentity(AuthenticationType, "oid", "roles");
        identity.AddClaim(new Claim("iss", issuer, ClaimValueTypes.String, issuer));
        identity.AddClaim(new Claim("aud", audience, ClaimValueTypes.String, issuer));
        foreach (var (type, value) in claims)
        {
            var values = value is IEnumerable list and not string ? list.Cast<object>() : [value];
            foreach (var item in values)
            {
                identity.AddClaim(new Claim(type, Convert.ToString(item, CultureInfo.InvariantCulture)!, ClaimValueTypes.String, issuer));
            }
        }

        return new ClaimsPrincipal(identity);
    }

    private TestPrincipalBuilder Set(TestTokenBuilder _) => this;
}
