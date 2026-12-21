namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>Signing key settings (<c>Auth:Keys</c>).</summary>
public sealed class KeyOptions
{
    /// <summary>Longest time cached signing keys are used without a refresh, in hours. Default 24.</summary>
    public int MaxCacheHours { get; set; } = 24;
}
