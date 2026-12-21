using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ADAFSA.Sdk.Auth.Telemetry;

/// <summary>
/// Who a log record is about. Holds the token identifier only as a SHA-256 hash, and drops a
/// value that looks like a token, so a token cannot reach a log by mistake.
/// </summary>
internal readonly partial record struct TelemetryIdentity
{
    public TelemetryIdentity(string? subjectId, string? clientId, string? tokenId)
    {
        SubjectId = Safe(subjectId);
        ClientId = Safe(clientId);
        TokenIdHash = string.IsNullOrEmpty(tokenId) ? null : Hash(tokenId);
    }

    public string? SubjectId { get; }

    public string? ClientId { get; }

    public string? TokenIdHash { get; }

    /// <summary>SHA-256 of the token identifier, lower-case hex (OQ-18 interim rule).</summary>
    public static string Hash(string tokenId) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(tokenId)));

    /// <summary>Longer than 256 characters or shaped like a compact token.</summary>
    public static bool LooksLikeToken(string value) => value.Length > 256 || TokenShape().IsMatch(value);

    private static string? Safe(string? value) =>
        value is null || !LooksLikeToken(value) ? value : AuthTelemetryNames.Unknown;

    /// <summary>A JWS or JWE compact token: three or five base64url parts joined by dots.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9_-]+(\.[A-Za-z0-9_-]*){2,4}$")]
    private static partial Regex TokenShape();
}
