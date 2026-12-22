namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>
/// A start-up rule of a feature (outbound clients, permissions, the environment guard).
/// All rules run in one validation, so one start shows every error.
/// </summary>
internal interface IAuthOptionsRule
{
    /// <summary>Adds one entry per broken rule: <c>&lt;setting&gt;: &lt;reason&gt;</c>, never a value.</summary>
    void Validate(AuthOptions options, ICollection<string> errors);
}
