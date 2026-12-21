using System.Text.RegularExpressions;

namespace ADAFSA.Sdk.Auth.UnitTests.Gates;

/// <summary>
/// Source rules of TASK-013 (SEC-001, AC-003-11): token work uses the Microsoft identity
/// libraries only. No own signing or encryption, and no own token splitting or decoding.
/// Hashing the token identifier (SHA-256) is allowed.
/// </summary>
internal static partial class SourceScanRules
{
    /// <summary>Signing and encryption types; not checked in the test kit, which creates test keys.</summary>
    public static IEnumerable<string> NoOwnCryptography(string file, string source) =>
        Signing().Matches(source).Select(m => $"{file}: uses {m.Value}; token cryptography belongs to Microsoft.IdentityModel.");

    /// <summary>Splitting a token at its dots or decoding its parts by hand.</summary>
    public static IEnumerable<string> NoOwnTokenParsing(string file, string source) =>
        TokenParsing().Matches(source).Select(m => $"{file}: '{m.Value}' parses a token by hand; use the token handler.");

    /// <summary>Only files under <c>Telemetry/</c> may use the logging, metrics and tracing types (US-035).</summary>
    public static IEnumerable<string> TelemetryOnlyThroughFacade(string file, string source) =>
        file.Replace('\\', '/').Contains("/Telemetry/", StringComparison.Ordinal)
            ? []
            : DirectTelemetry().Matches(source).Select(m => $"{file}: uses {m.Value}; write telemetry through AuthTelemetry.");

    /// <summary>
    /// In the two runtime packages, only files under <c>Errors/</c> may set 401, 403 or 503
    /// (US-016, TASK-042). Comment lines are skipped.
    /// </summary>
    public static IEnumerable<string> RefusalsOnlyFromErrors(string file, string source)
    {
        var path = file.Replace('\\', '/');
        if (path.StartsWith("ADAFSA.Sdk.Auth.TestKit/", StringComparison.Ordinal) || path.Contains("/Errors/", StringComparison.Ordinal))
        {
            return [];
        }

        var code = string.Join('\n', source.Split('\n').Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));
        return RefusalStatus().Matches(code).Select(m => $"{file}: sets a refusal with {m.Value}; use AuthResponseWriter.");
    }

    [GeneratedRegex(@"StatusCodes\.Status(401|403|503)\w*|HttpStatusCode\.(Unauthorized|Forbidden|ServiceUnavailable)|StatusCode\s*=\s*(401|403|503)\b|\b(Typed)?Results\.(Unauthorized|Forbid|Challenge)\b|\b(Challenge|Forbid)Async\(|\b(Unauthorized|Forbid|Challenge)(Object)?Result\b")]
    private static partial Regex RefusalStatus();

    [GeneratedRegex(@"\b(ILogger|ILogger<\w+>|LoggerMessage|Meter|ActivitySource|Activity\.Current)\b")]
    private static partial Regex DirectTelemetry();

    [GeneratedRegex(@"\b(RSA\w*|ECDsa\w*|ECDiffieHellman\w*|DSA\w*|HMAC\w*|Aes\w*|AsymmetricAlgorithm|SymmetricAlgorithm|ProtectedData|SignData|VerifyData|SignHash|VerifyHash)\b")]
    private static partial Regex Signing();

    [GeneratedRegex(@"\.Split\(\s*('\.'|""\."")|Base64Url\.Decode\w*|Convert\.FromBase64String|""eyJ")]
    private static partial Regex TokenParsing();
}
