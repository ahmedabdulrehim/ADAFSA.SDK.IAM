namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// Checks the rules of SPEC-AUTH-002 section 14 that do not need the environment, plus the
/// rules that features add. Collects every error before failing; messages name settings only.
/// </summary>
internal sealed class AuthOptionsValidator(IEnumerable<IAuthOptionsRule>? rules = null)
{
    private const string Prefix = AuthOptions.SectionName + ":";
    private static readonly string[] EnvironmentClasses = ["DEV", "TEST", "PROD"];
    private static readonly string[] AssuranceLevels = ["Basic", "Verified", "High"];
    private static readonly string[] OutboundModes = ["Workload", "OnBehalfOf", "Forward"];

    private readonly IAuthOptionsRule[] _rules = rules?.ToArray() ?? [];

    /// <summary>Returns one entry per broken rule; empty when the settings are valid.</summary>
    public IReadOnlyList<string> Validate(AuthOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var errors = new List<string>();

        CheckIssuers(options, errors);
        CheckProfiles(options, errors);
        CheckTimes(options, errors);
        CheckResilience(options.Resilience, errors);
        CheckDelegation(options, errors);
        CheckNames(options, errors);
        foreach (var rule in _rules)
        {
            rule.Validate(options, errors);
        }

        return errors;
    }

    /// <summary>Throws <see cref="AuthConfigurationException"/> listing every broken rule.</summary>
    public void ThrowIfInvalid(AuthOptions options)
    {
        var errors = Validate(options);
        if (errors.Count > 0)
        {
            throw new AuthConfigurationException(errors);
        }
    }

    private static void CheckIssuers(AuthOptions options, List<string> errors)
    {
        if (options.Issuers.Count == 0)
        {
            errors.Add(Prefix + "Issuers: at least one issuer is required.");
        }

        var addresses = new HashSet<Uri>();
        foreach (var (name, issuer) in options.Issuers)
        {
            var key = $"{Prefix}Issuers:{name}:";
            if (string.IsNullOrWhiteSpace(issuer.MetadataAddress))
            {
                errors.Add(key + "MetadataAddress: required.");
            }
            else if (!Uri.TryCreate(issuer.MetadataAddress, UriKind.Absolute, out var address) || address.Scheme != Uri.UriSchemeHttps)
            {
                errors.Add(key + "MetadataAddress: must be an absolute HTTPS address.");
            }
            else if (!addresses.Add(address))
            {
                errors.Add(key + "MetadataAddress: another issuer uses the same address.");
            }

            if (!issuer.Audiences.Any(a => !string.IsNullOrWhiteSpace(a)))
            {
                errors.Add(key + "Audiences: at least one audience is required.");
            }

            Required(issuer.IdentityPool, key + "IdentityPool", errors);
            Required(issuer.Profile, key + "Profile", errors);
            if (Required(issuer.EnvironmentClass, key + "EnvironmentClass", errors))
            {
                OneOf(issuer.EnvironmentClass, EnvironmentClasses, key + "EnvironmentClass", errors);
            }
        }
    }

    private static void CheckProfiles(AuthOptions options, List<string> errors)
    {
        foreach (var (name, issuer) in options.Issuers)
        {
            KnownProfile(options, issuer.Profile, $"{Prefix}Issuers:{name}:Profile", errors);
        }

        KnownProfile(options, options.TestIssuer?.Profile, Prefix + "TestIssuer:Profile", errors);
    }

    private static void KnownProfile(AuthOptions options, string? profile, string setting, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(profile)
            || string.Equals(profile, ClaimsMappingProfiles.EntraWorkforce, StringComparison.OrdinalIgnoreCase)
            || string.Equals(profile, ClaimsMappingProfiles.EntraCustomer, StringComparison.OrdinalIgnoreCase)
            || options.ClaimsMapping.ContainsKey(profile))
        {
            return;
        }

        errors.Add(setting + ": names no built-in profile and no entry under Auth:ClaimsMapping.");
    }

    private static void CheckTimes(AuthOptions options, List<string> errors)
    {
        AtLeast(options.ClockSkewMinutes, 0, Prefix + "ClockSkewMinutes", errors);
        AtLeast(options.Keys.MaxCacheHours, 1, Prefix + "Keys:MaxCacheHours", errors);
        AtLeast(options.Delegation.CacheSeconds, 0, Prefix + "Delegation:CacheSeconds", errors);
        AtLeast(options.Revocation.MaxLagSeconds, 1, Prefix + "Revocation:MaxLagSeconds", errors);
        AtLeast(options.Performance.P95Ms, 1, Prefix + "Performance:P95Ms", errors);

    }

    /// <summary>
    /// OQ-25 interim rule: only the <c>Custom</c> policy exists, and every value that is set must
    /// make sense. A value that is not set leaves its strategy out; nothing is invented.
    /// </summary>
    private static void CheckResilience(ResilienceOptions resilience, List<string> errors)
    {
        if (!string.Equals(resilience.Policy?.Trim(), ResilienceOptions.CustomPolicy, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add(Prefix + "Resilience:Policy: unknown policy; only Custom exists until the platform defaults are decided.");
        }

        foreach (var (name, pipeline) in new[]
        {
            ("Metadata", resilience.Metadata),
            ("TokenEndpoint", resilience.TokenEndpoint),
            ("Resolver", resilience.Resolver),
        })
        {
            var key = $"{Prefix}Resilience:{name}:";
            AtLeast(pipeline.TimeoutSeconds ?? 1, 1, key + "TimeoutSeconds", errors);
            AtLeast(pipeline.BreakSeconds ?? 1, 1, key + "BreakSeconds", errors);
            AtLeast(pipeline.Retries ?? 0, 0, key + "Retries", errors);
            AtLeast(pipeline.MaxParallelCalls ?? 1, 1, key + "MaxParallelCalls", errors);
            if (pipeline.BreakerFailureRatio is { } ratio && !(ratio > 0 && ratio <= 1))
            {
                errors.Add(key + "BreakerFailureRatio: must be above 0 and at most 1.");
            }

            if (pipeline.BreakerFailureRatio.HasValue != pipeline.BreakSeconds.HasValue)
            {
                errors.Add(key + "BreakerFailureRatio: set together with BreakSeconds, or neither.");
            }
        }
    }

    private static void CheckDelegation(AuthOptions options, List<string> errors)
    {
        if (options.Delegation.Enabled)
        {
            Required(options.Delegation.ResolverAddress, Prefix + "Delegation:ResolverAddress", errors, "required when delegation is enabled.");
        }
    }

    private static void CheckNames(AuthOptions options, List<string> errors)
    {
        foreach (var (permission, level) in options.Assurance.MinimumByPermission)
        {
            OneOf(level, AssuranceLevels, $"{Prefix}Assurance:MinimumByPermission:{permission}", errors);
        }

        foreach (var (name, profile) in options.ClaimsMapping)
        {
            for (var i = 0; i < profile.AssuranceRules.Count; i++)
            {
                OneOf(profile.AssuranceRules[i].Level, AssuranceLevels, $"{Prefix}ClaimsMapping:{name}:AssuranceRules:{i}:Level", errors);
            }
        }

        foreach (var (name, client) in options.Outbound)
        {
            if (client.Mode is not null)
            {
                OneOf(client.Mode, OutboundModes, $"{Prefix}Outbound:{name}:Mode", errors);
            }
        }
    }

    private static bool Required(string? value, string setting, List<string> errors, string reason = "required.")
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        errors.Add($"{setting}: {reason}");
        return false;
    }

    private static void OneOf(string? value, string[] allowed, string setting, List<string> errors)
    {
        if (!allowed.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add($"{setting}: must be one of {string.Join(", ", allowed)}.");
        }
    }

    private static void AtLeast(int value, int minimum, string setting, List<string> errors)
    {
        if (value < minimum)
        {
            errors.Add($"{setting}: must be {minimum} or more.");
        }
    }
}
