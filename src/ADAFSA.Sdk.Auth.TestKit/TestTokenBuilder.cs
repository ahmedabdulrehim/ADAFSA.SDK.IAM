using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ADAFSA.Sdk.Auth.TestKit;

/// <summary>The caller types a test token can stand for (SPEC-AUTH-004).</summary>
public enum TestCallerType
{
    /// <summary>A staff member from the workforce tenant.</summary>
    WorkforceUser,

    /// <summary>A customer from the customer tenant.</summary>
    CustomerUser,

    /// <summary>A UDP service with its workload identity (application token).</summary>
    Service,

    /// <summary>A system outside UDP (application token).</summary>
    ExternalSystem,
}

/// <summary>
/// Builds signed test tokens with the claims of the built-in Entra profiles. Defaults give a valid
/// workforce user token; the broken variants give one token per SPEC-AUTH-003 reason category.
/// </summary>
public sealed class TestTokenBuilder
{
    /// <summary>Audience of test tokens unless changed.</summary>
    public const string DefaultAudience = "api://udp-test-audience";

    private readonly TestIssuer _issuer;
    private readonly Dictionary<string, object> _claims = new(StringComparer.Ordinal);
    private readonly HashSet<string> _removed = new(StringComparer.Ordinal);
    private readonly List<string> _roles = [];
    private readonly List<string> _scopes = [];
    private TestCallerType _type = TestCallerType.WorkforceUser;
    private string _audience = DefaultAudience;
    private string? _issuerValue;
    private string? _level;
    private string? _orgUnit;
    private string _algorithm = SecurityAlgorithms.RsaSha256;
    private bool _unknownKey;
    private bool _idToken;
    private DateTimeOffset? _issuedAt;
    private TimeSpan _lifetimeShift;

    internal TestTokenBuilder(TestIssuer issuer) => _issuer = issuer;

    /// <summary>Sets the caller type. Default <see cref="TestCallerType.WorkforceUser"/>.</summary>
    public TestTokenBuilder For(TestCallerType type) => Set(() => _type = type);

    /// <summary>Sets the subject (<c>oid</c>).</summary>
    public TestTokenBuilder WithSubject(string subjectId) => WithClaim("oid", subjectId);

    /// <summary>Sets the identity tenant (<c>tid</c>).</summary>
    public TestTokenBuilder WithTenant(string tenantId) => WithClaim("tid", tenantId);

    /// <summary>Sets the calling client (<c>azp</c>).</summary>
    public TestTokenBuilder WithClient(string clientId) => WithClaim("azp", clientId);

    /// <summary>Sets the audience.</summary>
    public TestTokenBuilder WithAudience(string audience) => Set(() => _audience = audience);

    /// <summary>Adds roles; for applications these are application roles.</summary>
    public TestTokenBuilder WithRoles(params string[] roles) => Set(() => _roles.AddRange(roles));

    /// <summary>Adds delegated scopes. Users only.</summary>
    public TestTokenBuilder WithScopes(params string[] scopes) => Set(() => _scopes.AddRange(scopes));

    /// <summary>Sets the assurance level: <c>Basic</c>, <c>Verified</c> or <c>High</c>. Users only.</summary>
    /// <exception cref="ArgumentException">The level is not one of the three.</exception>
    public TestTokenBuilder WithAssurance(string level) => level is "Basic" or "Verified" or "High"
        ? Set(() => _level = level)
        : throw new ArgumentException("Assurance level must be Basic, Verified or High.", nameof(level));

    /// <summary>Sets the organisational unit (<c>orgUnit</c>). Workforce users only.</summary>
    public TestTokenBuilder WithOrgUnit(string orgUnit) => Set(() => _orgUnit = orgUnit);

    /// <summary>Sets the federated identity provider (<c>idp</c>).</summary>
    public TestTokenBuilder WithIdentityProvider(string provider) => WithClaim("idp", provider);

    /// <summary>Sets any claim, for profiles of other issuers.</summary>
    public TestTokenBuilder WithClaim(string type, object value) => Set(() => _claims[type] = value);

    /// <summary>Leaves a claim out (reason <c>mapping</c>).</summary>
    public TestTokenBuilder WithoutClaim(string type) => Set(() => _removed.Add(type));

    /// <summary>Expired an hour ago (reason <c>lifetime</c>).</summary>
    public TestTokenBuilder Expired() => Set(() => _lifetimeShift = TimeSpan.FromHours(-2));

    /// <summary>Valid only from an hour from now (reason <c>lifetime</c>).</summary>
    public TestTokenBuilder NotYetValid() => Set(() => _lifetimeShift = TimeSpan.FromHours(1));

    /// <summary>Claims another issuer (reason <c>issuer</c>).</summary>
    public TestTokenBuilder WithIssuer(string issuer) => Set(() => _issuerValue = issuer);

    /// <summary>Signed with a key the issuer never published (reason <c>signature</c>).</summary>
    public TestTokenBuilder SignedWithUnknownKey() => Set(() => _unknownKey = true);

    /// <summary>Signed with another algorithm, such as <c>RS512</c> (reason <c>algorithm</c>).</summary>
    public TestTokenBuilder SignedWith(string algorithm) => Set(() => _algorithm = algorithm);

    /// <summary>An ID token instead of an access token (reason <c>token_type</c>).</summary>
    public TestTokenBuilder AsIdToken() => Set(() => _idToken = true);

    /// <summary>Sets the issue time, for example before a revocation event (reason <c>revoked</c>).</summary>
    public TestTokenBuilder IssuedAt(DateTimeOffset issuedAt) => Set(() => _issuedAt = issuedAt);

    /// <summary>Creates the signed token.</summary>
    /// <exception cref="InvalidOperationException">The options combine things no real token has.</exception>
    public string Build()
    {
        var (claims, audience) = CreateClaims();
        var now = (_issuedAt ?? DateTimeOffset.UtcNow).Add(_lifetimeShift);
        var key = _unknownKey ? _issuer.UnpublishedKey : _issuer.SigningKey;
        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = IssuerValue,
            Audience = audience,
            Claims = claims,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = now.AddHours(1).UtcDateTime,
            SigningCredentials = new SigningCredentials(key, _algorithm),
        });
    }

    /// <summary>The <c>iss</c> value of the token.</summary>
    internal string IssuerValue => _issuerValue ?? _issuer.Authority.AbsoluteUri;

    /// <summary>The payload claims except issuer and times, and the audience. Shared with <see cref="TestPrincipalBuilder"/>.</summary>
    internal (Dictionary<string, object> Claims, string Audience) CreateClaims()
    {
        var application = _type is TestCallerType.Service or TestCallerType.ExternalSystem;
        if (application && (_scopes.Count > 0 || _level is not null))
        {
            throw new InvalidOperationException("Application tokens have no delegated scopes and no assurance level.");
        }

        if (_orgUnit is not null && _type != TestCallerType.WorkforceUser)
        {
            throw new InvalidOperationException("Only workforce users have an organisational unit.");
        }

        var claims = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["oid"] = Guid.NewGuid().ToString(),
            ["tid"] = Guid.NewGuid().ToString(),
            ["azp"] = Guid.NewGuid().ToString(),
            ["uti"] = Guid.NewGuid().ToString("N"),
            ["ver"] = "2.0",
        };
        if (application)
        {
            claims["idtyp"] = "app";
        }
        else
        {
            claims["scp"] = string.Join(' ', _scopes.Count > 0 ? _scopes : ["access_as_user"]);
            AddLevel(claims);
        }

        if (_roles.Count > 0)
        {
            claims["roles"] = _roles.ToArray();
        }

        if (_orgUnit is not null)
        {
            claims["orgUnit"] = _orgUnit;
        }

        foreach (var (type, value) in _claims)
        {
            claims[type] = value;
        }

        claims["sub"] = claims["oid"];
        var audience = _audience;
        if (_idToken)
        {
            claims.Remove("scp");
            claims.Remove("roles");
            claims["nonce"] = Guid.NewGuid().ToString("N");
            audience = (string)claims["azp"];
        }

        foreach (var type in _removed)
        {
            claims.Remove(type);
        }

        return (claims, audience);
    }

    /// <summary>
    /// Interim claim values until TASK-004 measures the real ones (OQ-17): workforce tokens carry
    /// the level as <c>amr</c> methods, customer tokens as an <c>acr</c> value.
    /// </summary>
    private void AddLevel(Dictionary<string, object> claims)
    {
        if (_type == TestCallerType.CustomerUser)
        {
            claims["acr"] = (_level ?? "Basic").ToLowerInvariant();
            return;
        }

        claims["amr"] = _level switch
        {
            "High" => new[] { "pwd", "mfa", "fido" },
            "Verified" => ["pwd", "mfa"],
            _ => ["pwd"],
        };
    }

    private TestTokenBuilder Set(Action change)
    {
        change();
        return this;
    }
}
