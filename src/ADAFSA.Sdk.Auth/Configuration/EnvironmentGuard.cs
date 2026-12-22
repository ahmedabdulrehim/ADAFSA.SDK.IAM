namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// Refuses non-production issuers and the test issuer outside DEV and TEST (SPEC-AUTH-002,
/// FR-007, SEC-003, VE-012, VE-013). Every other environment name, including a missing or
/// misspelled one, is protected (DP-07). The environment comes from the host, never from an
/// <c>Auth</c> setting, so a wrong setting cannot switch the guard off.
/// </summary>
internal sealed class EnvironmentGuard(string? environmentName, bool testIssuerConfigured) : IAuthOptionsRule
{
    private const string ProductionClass = "PROD";
    private static readonly string[] OpenEnvironments = ["DEV", "TEST"];

    /// <summary>Whether the current environment may use non-production issuers and the test issuer.</summary>
    public bool IsOpen { get; } = OpenEnvironments.Contains(environmentName?.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public void Validate(AuthOptions options, ICollection<string> errors)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(errors);

        foreach (var (name, issuer) in options.Issuers)
        {
            if (string.Equals(name, TestIssuerOptions.ReservedName, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add($"Auth:Issuers:{name}: the test issuer name is reserved; configure the test issuer under Auth:TestIssuer.");
            }

            if (!IsOpen && !string.Equals(issuer.EnvironmentClass, ProductionClass, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add($"Auth:Issuers:{name}:EnvironmentClass: only PROD issuers are allowed outside DEV and TEST.");
            }
        }

        if (!IsOpen && (testIssuerConfigured || options.TestIssuer is not null))
        {
            errors.Add("Auth:TestIssuer: the test issuer is not allowed outside DEV and TEST; remove the section.");
        }
    }
}
