namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>One trusted issuer. Its name is the key under <c>Auth:Issuers</c>.</summary>
public sealed class IssuerOptions
{
    /// <summary>HTTPS address of the OpenID Connect metadata document. Required.</summary>
    public string? MetadataAddress { get; set; }

    /// <summary>Accepted audiences. At least one is required.</summary>
    public IList<string> Audiences { get; } = new List<string>();

    /// <summary>Identity pool of the users of this issuer, for example workforce or customer. Required.</summary>
    public string? IdentityPool { get; set; }

    /// <summary>Name of the claims mapping profile. Required.</summary>
    public string? Profile { get; set; }

    /// <summary>Environment class of the issuer: <c>DEV</c>, <c>TEST</c> or <c>PROD</c>. Required.</summary>
    public string? EnvironmentClass { get; set; }
}

/// <summary>The test kit issuer: the fields of an issuer without a metadata address (SPEC-AUTH-015).</summary>
public sealed class TestIssuerOptions
{
    /// <summary>
    /// Reserved issuer name of the test kit (DP-22). It is refused under <c>Auth:Issuers</c>
    /// in every environment.
    /// </summary>
    public const string ReservedName = "udp-test-issuer";

    /// <summary>Accepted audiences.</summary>
    public IList<string> Audiences { get; } = new List<string>();

    /// <summary>Identity pool of the test users.</summary>
    public string? IdentityPool { get; set; }

    /// <summary>Name of the claims mapping profile.</summary>
    public string? Profile { get; set; }
}
