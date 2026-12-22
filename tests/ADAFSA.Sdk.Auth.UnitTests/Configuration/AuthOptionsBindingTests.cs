using ADAFSA.Sdk.Auth.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Configuration;

public sealed class AuthOptionsBindingTests
{
    private static readonly Dictionary<string, string?> RequiredOnly = new()
    {
        ["Auth:Issuers:workforce:MetadataAddress"] = "https://login.example/v2.0/.well-known/openid-configuration",
        ["Auth:Issuers:workforce:Audiences:0"] = "api://udp-service",
        ["Auth:Issuers:workforce:IdentityPool"] = "Workforce",
        ["Auth:Issuers:workforce:Profile"] = "EntraWorkforce",
        ["Auth:Issuers:workforce:EnvironmentClass"] = "PROD",
    };

    private static AuthOptions Read(IDictionary<string, string?> values)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var options = new AuthOptions();
        AuthConfiguration.Bind(configuration, options);
        return options;
    }

    [Fact]
    public void Every_optional_setting_has_the_SRS_default_when_only_required_settings_are_given()
    {
        var options = Read(RequiredOnly);

        Assert.Equal(5, options.ClockSkewMinutes);
        Assert.Equal(["RS256"], options.AllowedAlgorithms);
        Assert.Equal(24, options.Keys.MaxCacheHours);
        Assert.Empty(options.Assurance.MinimumByPermission);
        Assert.Empty(options.Outbound);
        Assert.Empty(options.ClaimsMapping);
        Assert.True(options.Delegation.Enabled);
        Assert.Equal("X-UDP-Acting-For", options.Delegation.HeaderName);
        Assert.Null(options.Delegation.ResolverAddress);
        Assert.Equal(60, options.Delegation.CacheSeconds);
        Assert.Empty(options.AssertedUser.TrustedClients);
        Assert.True(options.Revocation.Enabled);
        Assert.Equal(300, options.Revocation.MaxLagSeconds);
        Assert.Equal("Custom", options.Resilience.Policy);
        Assert.Null(options.Resilience.Metadata.TimeoutSeconds);
        Assert.Equal(2, options.Performance.P95Ms);
        Assert.Null(options.Logging.SuccessEvents);
        Assert.Null(options.TestIssuer);
    }

    [Fact]
    public void Issuer_names_are_compared_without_case()
    {
        Assert.True(Read(RequiredOnly).Issuers.ContainsKey("WORKFORCE"));
    }

    [Fact]
    public void Issuer_is_bound_by_name_with_all_fields()
    {
        var issuer = Assert.Single(Read(RequiredOnly).Issuers);

        Assert.Equal("workforce", issuer.Key);
        Assert.Equal("https://login.example/v2.0/.well-known/openid-configuration", issuer.Value.MetadataAddress);
        Assert.Equal(["api://udp-service"], issuer.Value.Audiences);
        Assert.Equal("Workforce", issuer.Value.IdentityPool);
        Assert.Equal("EntraWorkforce", issuer.Value.Profile);
        Assert.Equal("PROD", issuer.Value.EnvironmentClass);
    }

    [Fact]
    public void Configured_values_replace_the_defaults()
    {
        var values = new Dictionary<string, string?>(RequiredOnly)
        {
            ["Auth:ClockSkewMinutes"] = "0",
            ["Auth:Keys:MaxCacheHours"] = "12",
            ["Auth:AllowedAlgorithms:0"] = "PS256",
            ["Auth:Delegation:CacheSeconds"] = "0",
            ["Auth:Outbound:orders:Mode"] = "Workload",
            ["Auth:Outbound:orders:External"] = "true",
            ["Auth:Resilience:Resolver:MaxParallelCalls"] = "8",
            ["Auth:ClaimsMapping:partner:AssuranceRules:0:Claim"] = "acr",
            ["Auth:ClaimsMapping:partner:AssuranceRules:0:Value"] = "high",
            ["Auth:ClaimsMapping:partner:AssuranceRules:0:Level"] = "High",
            ["Auth:TestIssuer:IdentityPool"] = "Workforce",
        };

        var options = Read(values);

        Assert.Equal(0, options.ClockSkewMinutes);
        Assert.Equal(12, options.Keys.MaxCacheHours);
        Assert.Equal(["PS256"], options.AllowedAlgorithms);
        Assert.Equal(0, options.Delegation.CacheSeconds);
        Assert.Equal("Workload", options.Outbound["ORDERS"].Mode);
        Assert.True(options.Outbound["orders"].External);
        Assert.Equal(8, options.Resilience.Resolver.MaxParallelCalls);
        Assert.Equal("High", Assert.Single(options.ClaimsMapping["partner"].AssuranceRules).Level);
        Assert.Equal("Workforce", options.TestIssuer?.IdentityPool);
    }
}
