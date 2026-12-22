using ADAFSA.Sdk.Auth.Configuration;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Configuration;

public sealed class EnvironmentGuardTests
{
    private static readonly string?[] OpenNames = ["DEV", "TEST", "dev", "Test"];
    private static readonly string?[] ProtectedNames = ["PROD", "UAT", "DR", "prod", "PRDO", "Development", "Production", "", " ", null];

    public static TheoryData<string?, string, bool, bool> Matrix()
    {
        var data = new TheoryData<string?, string, bool, bool>();
        foreach (var name in OpenNames.Concat(ProtectedNames))
        {
            var open = OpenNames.Contains(name);
            foreach (var issuerClass in new[] { "DEV", "TEST", "PROD", "test" })
            {
                foreach (var testIssuer in new[] { false, true })
                {
                    var allowed = open || (!testIssuer && string.Equals(issuerClass, "PROD", StringComparison.OrdinalIgnoreCase));
                    data.Add(name, issuerClass, testIssuer, allowed);
                }
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void Only_DEV_and_TEST_allow_non_production_issuers_and_the_test_issuer(string? environment, string issuerClass, bool testIssuer, bool allowed)
    {
        var options = Options(("workforce", issuerClass));

        var errors = Run(new EnvironmentGuard(environment, testIssuer), options);

        Assert.Equal(allowed, errors.Count == 0);
    }

    [Fact]
    public void Refusal_names_the_issuer_and_the_setting()
    {
        var errors = Run(new EnvironmentGuard("PROD", testIssuerConfigured: true), Options(("partner-test", "TEST"), ("workforce", "PROD")));

        Assert.Equal(2, errors.Count);
        Assert.Contains(errors, e => e.StartsWith("Auth:Issuers:partner-test:EnvironmentClass:", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.StartsWith("Auth:TestIssuer:", StringComparison.Ordinal));
        Assert.DoesNotContain(errors, e => e.Contains("workforce", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("DEV")]
    [InlineData("PROD")]
    [InlineData("UAT")]
    public void Reserved_test_issuer_name_is_refused_in_every_environment(string environment)
    {
        var errors = Run(new EnvironmentGuard(environment, testIssuerConfigured: false), Options((TestIssuerOptions.ReservedName, "PROD")));

        Assert.Contains(errors, e => e.StartsWith($"Auth:Issuers:{TestIssuerOptions.ReservedName}:", StringComparison.Ordinal));
    }

    [Fact]
    public void DR_starts_with_production_issuers()
    {
        Assert.Empty(Run(new EnvironmentGuard("DR", testIssuerConfigured: false), Options(("workforce", "PROD"), ("customer", "PROD"))));
    }

    [Fact]
    public void Bound_test_issuer_counts_as_configured_even_without_the_section_flag()
    {
        var options = Options(("workforce", "PROD"));
        options.TestIssuer = new TestIssuerOptions();

        Assert.Single(Run(new EnvironmentGuard("PROD", testIssuerConfigured: false), options));
    }

    private static AuthOptions Options(params (string Name, string Class)[] issuers)
    {
        var options = new AuthOptions();
        foreach (var (name, issuerClass) in issuers)
        {
            options.Issuers[name] = new IssuerOptions { EnvironmentClass = issuerClass };
        }

        return options;
    }

    private static List<string> Run(EnvironmentGuard guard, AuthOptions options)
    {
        var errors = new List<string>();
        guard.Validate(options, errors);
        return errors;
    }
}
