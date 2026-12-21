namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// A claims mapping profile: the claim that feeds each principal field and the value rules
/// (SPEC-AUTH-004 section 11, DP-30). Unset fields take the value of the built-in profile.
/// </summary>
public sealed class ClaimsMappingProfileOptions
{
    /// <summary>Claim with the subject identifier.</summary>
    public string? SubjectId { get; set; }

    /// <summary>Claim with the identity tenant.</summary>
    public string? IdentityTenantId { get; set; }

    /// <summary>Claims with the client identifier, in order of preference.</summary>
    public IList<string> ClientId { get; } = new List<string>();

    /// <summary>Claim with the roles.</summary>
    public string? Roles { get; set; }

    /// <summary>Claim with the scopes.</summary>
    public string? Scopes { get; set; }

    /// <summary>Claim with the organisational unit.</summary>
    public string? OrgUnitId { get; set; }

    /// <summary>Claim with the federated identity provider.</summary>
    public string? IdentityProvider { get; set; }

    /// <summary>Claim with the display name.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Claim with the token identifier; the principal keeps only its hash.</summary>
    public string? TokenId { get; set; }

    /// <summary>Ordered rules that set the assurance level. No match means <c>Basic</c>.</summary>
    public IList<AssuranceRuleOptions> AssuranceRules { get; } = new List<AssuranceRuleOptions>();

    /// <summary>Positive marker of an application token.</summary>
    public ClaimValueOptions? ApplicationMarker { get; set; }
}

/// <summary>A claim and the value it must have.</summary>
public class ClaimValueOptions
{
    /// <summary>Claim type.</summary>
    public string? Claim { get; set; }

    /// <summary>Claim value.</summary>
    public string? Value { get; set; }
}

/// <summary>An assurance rule: when the claim has the value, the principal gets the level.</summary>
public sealed class AssuranceRuleOptions : ClaimValueOptions
{
    /// <summary>Assurance level: <c>Basic</c>, <c>Verified</c> or <c>High</c>.</summary>
    public string? Level { get; set; }
}
