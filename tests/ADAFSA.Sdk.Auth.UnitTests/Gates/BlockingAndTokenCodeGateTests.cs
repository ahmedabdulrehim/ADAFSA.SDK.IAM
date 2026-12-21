using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Gates;

public sealed class BlockingAndTokenCodeGateTests
{
    [Fact]
    public void SDK_source_has_no_own_token_cryptography_or_parsing()
    {
        var src = Path.Combine(DependencyGateTests.RepositoryRoot(), "src");
        var violations = new List<string>();
        foreach (var file in Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)))
        {
            var name = Path.GetRelativePath(src, file);
            var source = File.ReadAllText(file);
            violations.AddRange(SourceScanRules.NoOwnTokenParsing(name, source));
            violations.AddRange(SourceScanRules.TelemetryOnlyThroughFacade(name, source));
            violations.AddRange(SourceScanRules.RefusalsOnlyFromErrors(name, source));
            if (!name.StartsWith("ADAFSA.Sdk.Auth.TestKit", StringComparison.Ordinal))
            {
                violations.AddRange(SourceScanRules.NoOwnCryptography(name, source));
            }
        }

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData("using var rsa = RSA.Create();")]
    [InlineData("var ok = key.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);")]
    [InlineData("using var mac = new HMACSHA256(secret);")]
    [InlineData("using var aes = Aes.Create();")]
    public void Own_cryptography_fails(string code)
    {
        Assert.NotEmpty(SourceScanRules.NoOwnCryptography("Sample.cs", code));
    }

    [Fact]
    public void Hashing_the_token_identifier_is_allowed()
    {
        Assert.Empty(SourceScanRules.NoOwnCryptography("Sample.cs", "var hash = SHA256.HashData(Encoding.UTF8.GetBytes(tokenId));"));
    }

    [Theory]
    [InlineData("var parts = token.Split('.');")]
    [InlineData("var parts = token.Split(\".\");")]
    [InlineData("var payload = Base64Url.DecodeFromChars(parts[1]);")]
    [InlineData("var bytes = Convert.FromBase64String(segment);")]
    [InlineData("if (header.StartsWith(\"eyJ\")) { }")]
    public void Own_token_parsing_fails(string code)
    {
        Assert.NotEmpty(SourceScanRules.NoOwnTokenParsing("Sample.cs", code));
    }

    [Theory]
    [InlineData("private readonly ILogger<TokenValidator> _logger;")]
    [InlineData("logger.LogInformation(\"token {Token}\", token); ILogger log = logger;")]
    [InlineData("private static readonly Meter Meter = new(\"x\");")]
    [InlineData("using var span = new ActivitySource(\"x\").StartActivity();")]
    public void Direct_telemetry_outside_the_facade_fails(string code)
    {
        Assert.NotEmpty(SourceScanRules.TelemetryOnlyThroughFacade(Path.Combine("ADAFSA.Sdk.Auth", "Validation", "TokenValidator.cs"), code));
        Assert.Empty(SourceScanRules.TelemetryOnlyThroughFacade(Path.Combine("ADAFSA.Sdk.Auth", "Telemetry", "AuthTelemetry.cs"), code));
    }

    [Theory]
    [InlineData("context.Response.StatusCode = 401;")]
    [InlineData("context.Response.StatusCode = StatusCodes.Status403Forbidden;")]
    [InlineData("return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);")]
    [InlineData("return Results.Unauthorized();")]
    [InlineData("await context.ForbidAsync();")]
    [InlineData("return new UnauthorizedObjectResult(error);")]
    public void Refusal_outside_Errors_fails(string code)
    {
        Assert.NotEmpty(SourceScanRules.RefusalsOnlyFromErrors(Path.Combine("ADAFSA.Sdk.Auth.AspNetCore", "Endpoints", "Guard.cs"), code));
        Assert.Empty(SourceScanRules.RefusalsOnlyFromErrors(Path.Combine("ADAFSA.Sdk.Auth.AspNetCore", "Errors", "AuthResponseWriter.cs"), code));
        Assert.Empty(SourceScanRules.RefusalsOnlyFromErrors(Path.Combine("ADAFSA.Sdk.Auth.AspNetCore", "Endpoints", "Guard.cs"), "/// <summary>Answers 401.</summary>\n// " + code));
    }

    [Fact]
    public void Ban_list_covers_every_blocking_wait()
    {
        var banned = File.ReadAllLines(Path.Combine(DependencyGateTests.RepositoryRoot(), "BannedSymbols.txt"))
            .Select(l => l.Split(';')[0])
            .ToHashSet(StringComparer.Ordinal);

        Assert.Subset(banned, new HashSet<string>(StringComparer.Ordinal)
        {
            "M:System.Threading.Tasks.Task.Wait",
            "P:System.Threading.Tasks.Task`1.Result",
            "M:System.Runtime.CompilerServices.TaskAwaiter.GetResult",
            "M:System.Runtime.CompilerServices.TaskAwaiter`1.GetResult",
            "M:System.Runtime.CompilerServices.ValueTaskAwaiter`1.GetResult",
        });
    }
}
