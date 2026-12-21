namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// The <c>Auth</c> settings break one or more rules. The service does not start.
/// The message names settings only, never their values.
/// </summary>
public sealed class AuthConfigurationException : Exception
{
    /// <summary>Creates the exception with every broken rule.</summary>
    /// <param name="errors">One entry per broken rule, starting with the setting name.</param>
    public AuthConfigurationException(IReadOnlyList<string> errors)
        : base(Format(errors))
    {
        Errors = errors;
    }

    /// <summary>One entry per broken rule.</summary>
    public IReadOnlyList<string> Errors { get; }

    private static string Format(IReadOnlyList<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return $"The Auth settings are invalid ({errors.Count}):{Environment.NewLine} - "
            + string.Join(Environment.NewLine + " - ", errors);
    }
}
