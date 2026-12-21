namespace ADAFSA.Sdk.Auth.TestKit;

/// <summary>Entry point of the test kit: creates test issuers and their tokens (SPEC-AUTH-015).</summary>
public static class UdpAuthTestKit
{
    /// <summary>Default address of a test issuer. It never resolves outside the test process.</summary>
    public static readonly Uri DefaultAuthority = new("https://udp-test-issuer.invalid/");

    /// <summary>Creates a test issuer with a fresh key.</summary>
    /// <param name="authority">Issuer address; must be HTTPS. Defaults to <see cref="DefaultAuthority"/>.</param>
    public static TestIssuer CreateIssuer(Uri? authority = null)
    {
        authority ??= DefaultAuthority;
        if (!authority.IsAbsoluteUri || authority.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException("The test issuer address must be an absolute HTTPS address.", nameof(authority));
        }

        return new TestIssuer(authority.AbsoluteUri.EndsWith('/') ? authority : new Uri(authority.AbsoluteUri + "/"));
    }
}
