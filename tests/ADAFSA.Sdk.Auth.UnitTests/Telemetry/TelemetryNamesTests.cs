using System.Text.RegularExpressions;
using ADAFSA.Sdk.Auth.Telemetry;
using ADAFSA.Sdk.Auth.UnitTests.Gates;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Telemetry;

public sealed class TelemetryNamesTests
{
    [Fact]
    public void Metric_names_match_SPEC_AUTH_014()
    {
        var spec = File.ReadAllText(Path.Combine(DependencyGateTests.RepositoryRoot(), "docs", "02-Specifications", "SPEC-AUTH-014-Observability.md"));
        var specified = Regex.Matches(spec, @"^\| `(udp\.auth\.[a-z_]+)` \|", RegexOptions.Multiline).Select(m => m.Groups[1].Value).Order();

        Assert.Equal(specified, AuthTelemetryNames.Metrics.Order());
    }

    [Fact]
    public void Validation_reason_labels_are_the_categories_of_SPEC_AUTH_003()
    {
        var labels = new[] { AuthReason.Missing, AuthReason.Lifetime, AuthReason.Signature, AuthReason.Issuer, AuthReason.Audience, AuthReason.Algorithm, AuthReason.TokenType, AuthReason.Revoked, AuthReason.Mapping, AuthReason.Other }
            .Select(r => r.ToLabel());

        Assert.Equal(["missing", "lifetime", "signature", "issuer", "audience", "algorithm", "token_type", "revoked", "mapping", "other"], labels);
    }

    [Fact]
    public void Token_identifier_is_kept_only_as_its_SHA_256_hash()
    {
        var identity = new TelemetryIdentity("subject", "client", "abc");

        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", identity.TokenIdHash);
    }

    [Theory]
    [InlineData("eyJhbGciOiJSUzI1NiJ9.eyJzdWIiOiIxIn0.c2ln")]
    [InlineData("eyJhbGciOiJSU0EtT0FFUCJ9.a2V5.aXY.Y2lwaGVy.dGFn")]
    [InlineData("header.payload.")]
    public void Token_shaped_subject_or_client_becomes_unknown(string value)
    {
        var identity = new TelemetryIdentity(value, value, null);

        Assert.Equal("unknown", identity.SubjectId);
        Assert.Equal("unknown", identity.ClientId);
        Assert.Null(identity.TokenIdHash);
    }

    [Theory]
    [InlineData("8a1f2c3d-0000-4e5f-9a6b-7c8d9e0f1a2b")]
    [InlineData("https://login.microsoftonline.com/tenant/v2.0|8a1f2c3d")]
    public void Ordinary_identifiers_are_kept(string value)
    {
        Assert.Equal(value, new TelemetryIdentity(value, value, null).SubjectId);
    }
}
