using Microsoft.Extensions.Configuration;

namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>Reads <see cref="AuthOptions"/> from configuration and applies the defaults that binding cannot set.</summary>
internal static class AuthConfiguration
{
    /// <summary>Binds the <c>Auth</c> section into <paramref name="options"/>.</summary>
    public static void Bind(IConfiguration configuration, AuthOptions options)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(options);

        configuration.GetSection(AuthOptions.SectionName).Bind(options);
        ApplyDefaults(options);
    }

    /// <summary>
    /// Whether <c>Auth:TestIssuer</c> is present, even empty. An empty section binds to nothing,
    /// but it still counts as test issuer configuration (SPEC-AUTH-002 section 16).
    /// </summary>
    public static bool HasTestIssuerSection(IConfiguration configuration)
    {
        var section = configuration.GetSection(AuthOptions.SectionName + ":TestIssuer");
        return section.Value is not null || section.GetChildren().Any();
    }

    /// <summary>
    /// Sets list defaults after binding. A list initialised with a default would be extended,
    /// not replaced, by configured values.
    /// </summary>
    public static void ApplyDefaults(AuthOptions options)
    {
        if (options.AllowedAlgorithms.Count == 0)
        {
            options.AllowedAlgorithms.Add(AuthOptions.DefaultAlgorithm);
        }
    }
}
