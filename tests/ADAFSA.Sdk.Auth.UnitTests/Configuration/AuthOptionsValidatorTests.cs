using ADAFSA.Sdk.Auth.Configuration;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Configuration;

public sealed class AuthOptionsValidatorTests
{
    private const string Secret = "do-not-print-this-value";

    private static AuthOptions Valid()
    {
        var options = new AuthOptions();
        var issuer = new IssuerOptions
        {
            MetadataAddress = "https://login.example/.well-known/openid-configuration",
            IdentityPool = "Workforce",
            Profile = ClaimsMappingProfiles.EntraWorkforce,
            EnvironmentClass = "PROD",
        };
        issuer.Audiences.Add("api://udp-service");
        options.Issuers["workforce"] = issuer;
        options.Delegation.ResolverAddress = "https://delegation.example/";
        AuthConfiguration.ApplyDefaults(options);
        return options;
    }

    public static TheoryData<string, Action<AuthOptions>, string> BrokenRules => new()
    {
        { "no issuer", o => o.Issuers.Clear(), "Auth:Issuers" },
        { "missing metadata", o => o.Issuers["workforce"].MetadataAddress = null, "Auth:Issuers:workforce:MetadataAddress" },
        { "metadata not HTTPS", o => o.Issuers["workforce"].MetadataAddress = "http://login.example/", "Auth:Issuers:workforce:MetadataAddress" },
        { "metadata not absolute", o => o.Issuers["workforce"].MetadataAddress = "/metadata", "Auth:Issuers:workforce:MetadataAddress" },
        { "no audience", o => o.Issuers["workforce"].Audiences.Clear(), "Auth:Issuers:workforce:Audiences" },
        { "missing pool", o => o.Issuers["workforce"].IdentityPool = " ", "Auth:Issuers:workforce:IdentityPool" },
        { "missing profile", o => o.Issuers["workforce"].Profile = null, "Auth:Issuers:workforce:Profile" },
        { "unknown profile", o => o.Issuers["workforce"].Profile = "Unknown", "Auth:Issuers:workforce:Profile" },
        { "missing class", o => o.Issuers["workforce"].EnvironmentClass = null, "Auth:Issuers:workforce:EnvironmentClass" },
        { "unknown class", o => o.Issuers["workforce"].EnvironmentClass = "STAGING", "Auth:Issuers:workforce:EnvironmentClass" },
        { "duplicate metadata", o => o.Issuers["copy"] = Copy(o.Issuers["workforce"]), "Auth:Issuers:copy:MetadataAddress" },
        { "resolver missing", o => o.Delegation.ResolverAddress = null, "Auth:Delegation:ResolverAddress" },
        { "negative skew", o => o.ClockSkewMinutes = -1, "Auth:ClockSkewMinutes" },
        { "zero key cache", o => o.Keys.MaxCacheHours = 0, "Auth:Keys:MaxCacheHours" },
        { "negative grant cache", o => o.Delegation.CacheSeconds = -1, "Auth:Delegation:CacheSeconds" },
        { "zero revocation lag", o => o.Revocation.MaxLagSeconds = 0, "Auth:Revocation:MaxLagSeconds" },
        { "zero latency target", o => o.Performance.P95Ms = 0, "Auth:Performance:P95Ms" },
        { "zero timeout", o => o.Resilience.Resolver.TimeoutSeconds = 0, "Auth:Resilience:Resolver:TimeoutSeconds" },
        { "zero break", o => { o.Resilience.Metadata.BreakSeconds = 0; o.Resilience.Metadata.BreakerFailureRatio = 0.5; }, "Auth:Resilience:Metadata:BreakSeconds" },
        { "unknown policy", o => o.Resilience.Policy = "PlatformDefault", "Auth:Resilience:Policy" },
        { "negative retries", o => o.Resilience.TokenEndpoint.Retries = -1, "Auth:Resilience:TokenEndpoint:Retries" },
        { "zero parallel calls", o => o.Resilience.Resolver.MaxParallelCalls = 0, "Auth:Resilience:Resolver:MaxParallelCalls" },
        { "zero failure ratio", o => { o.Resilience.Resolver.BreakerFailureRatio = 0; o.Resilience.Resolver.BreakSeconds = 30; }, "Auth:Resilience:Resolver:BreakerFailureRatio" },
        { "failure ratio above 1", o => { o.Resilience.Resolver.BreakerFailureRatio = 1.5; o.Resilience.Resolver.BreakSeconds = 30; }, "Auth:Resilience:Resolver:BreakerFailureRatio" },
        { "ratio without break time", o => o.Resilience.Metadata.BreakerFailureRatio = 0.5, "Auth:Resilience:Metadata:BreakerFailureRatio" },
        { "break time without ratio", o => o.Resilience.Metadata.BreakSeconds = 30, "Auth:Resilience:Metadata:BreakerFailureRatio" },
        { "unknown minimum level", o => o.Assurance.MinimumByPermission["orders.approve"] = "Gold", "Auth:Assurance:MinimumByPermission:orders.approve" },
        { "unknown rule level", o => o.ClaimsMapping["partner"] = Rule("Gold"), "Auth:ClaimsMapping:partner:AssuranceRules:0:Level" },
        { "unknown mode", o => o.Outbound["orders"] = new OutboundClientOptions { Mode = "Impersonate" }, "Auth:Outbound:orders:Mode" },
        { "unknown test profile", o => o.TestIssuer = new TestIssuerOptions { Profile = "Unknown" }, "Auth:TestIssuer:Profile" },
    };

    public static TheoryData<string, Action<AuthOptions>> AcceptedEdges => new()
    {
        { "zero skew", o => o.ClockSkewMinutes = 0 },
        { "grant cache off", o => o.Delegation.CacheSeconds = 0 },
        { "delegation off without resolver", o => { o.Delegation.Enabled = false; o.Delegation.ResolverAddress = null; } },
        { "custom profile", o => { o.ClaimsMapping["partner"] = Rule("High"); o.Issuers["workforce"].Profile = "PARTNER"; } },
        { "customer profile", o => o.Issuers["workforce"].Profile = ClaimsMappingProfiles.EntraCustomer },
        { "class in lower case", o => o.Issuers["workforce"].EnvironmentClass = "test" },
        { "known levels and modes", o => { o.Assurance.MinimumByPermission["a"] = "Verified"; o.Outbound["b"] = new OutboundClientOptions { Mode = "OnBehalfOf" }; } },
        { "no mode", o => o.Outbound["b"] = new OutboundClientOptions() },
        { "policy in lower case", o => o.Resilience.Policy = "custom" },
        { "full pipeline", o => { var r = o.Resilience.Resolver; r.TimeoutSeconds = 1; r.Retries = 0; r.BreakerFailureRatio = 1; r.BreakSeconds = 1; r.MaxParallelCalls = 1; } },
    };

    [Fact]
    public void Valid_settings_pass()
    {
        Assert.Empty(new AuthOptionsValidator().Validate(Valid()));
    }

    [Theory]
    [MemberData(nameof(BrokenRules))]
    public void Broken_rule_is_reported_with_its_setting_name(string rule, Action<AuthOptions> breakIt, string setting)
    {
        var options = Valid();
        breakIt(options);

        var errors = new AuthOptionsValidator().Validate(options);

        Assert.True(errors.Any(e => e.StartsWith(setting + ":", StringComparison.Ordinal)), $"{rule}: {string.Join(" | ", errors)}");
    }

    [Theory]
    [MemberData(nameof(AcceptedEdges))]
    public void Allowed_edge_case_passes(string rule, Action<AuthOptions> change)
    {
        var options = Valid();
        change(options);

        Assert.True(new AuthOptionsValidator().Validate(options).Count == 0, rule);
    }

    [Fact]
    public void All_broken_rules_are_reported_in_one_exception_without_values()
    {
        var options = Valid();
        options.Issuers["workforce"].MetadataAddress = "http://" + Secret;
        options.ClockSkewMinutes = -1;
        options.Outbound["orders"] = new OutboundClientOptions { Mode = Secret };

        var exception = Assert.Throws<AuthConfigurationException>(() => new AuthOptionsValidator().ThrowIfInvalid(options));

        Assert.Equal(3, exception.Errors.Count);
        Assert.Contains("Auth:Issuers:workforce:MetadataAddress", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Auth:ClockSkewMinutes", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Auth:Outbound:orders:Mode", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Added_rules_run_in_the_same_validation()
    {
        var validator = new AuthOptionsValidator([new FixedRule("Auth:Outbound:orders:Audience: required.")]);
        var options = Valid();
        options.ClockSkewMinutes = -1;

        Assert.Equal(2, validator.Validate(options).Count);
    }

    private static IssuerOptions Copy(IssuerOptions source)
    {
        var copy = new IssuerOptions { MetadataAddress = "https://LOGIN.example/.well-known/openid-configuration", IdentityPool = source.IdentityPool, Profile = source.Profile, EnvironmentClass = source.EnvironmentClass };
        copy.Audiences.Add("api://other");
        return copy;
    }

    private static ClaimsMappingProfileOptions Rule(string level)
    {
        var profile = new ClaimsMappingProfileOptions();
        profile.AssuranceRules.Add(new AssuranceRuleOptions { Claim = "acr", Value = "x", Level = level });
        return profile;
    }

    private sealed class FixedRule(string error) : IAuthOptionsRule
    {
        public void Validate(AuthOptions options, ICollection<string> errors) => errors.Add(error);
    }
}
