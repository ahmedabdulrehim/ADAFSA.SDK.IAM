using System.Reflection;
using PublicApiGenerator;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.PublicApi;

/// <summary>
/// The public surface of each package equals its approved file (TPL-12, SPEC-AUTH-001 section 10).
/// To approve a change, see docs/contributing.md.
/// </summary>
public sealed class PublicApiTests
{
    public static TheoryData<string> Packages => new() { "ADAFSA.Sdk.Auth", "ADAFSA.Sdk.Auth.AspNetCore", "ADAFSA.Sdk.Auth.TestKit" };

    [Theory]
    [MemberData(nameof(Packages))]
    public void Public_api_matches_the_approved_file(string package)
    {
        var api = Generate(Assembly.Load(package));
        var folder = Path.Combine(RepositoryRoot(), "src", package);
        var approvedPath = Path.Combine(folder, "PublicApi.approved.txt");
        var receivedPath = Path.Combine(folder, "PublicApi.received.txt");
        var approved = File.Exists(approvedPath) ? Normalize(File.ReadAllText(approvedPath)) : string.Empty;

        if (approved == api)
        {
            File.Delete(receivedPath);
            return;
        }

        File.WriteAllText(receivedPath, api);
        Assert.Fail($"The public API of {package} changed. Compare {receivedPath} with PublicApi.approved.txt; see docs/contributing.md to approve it.");
    }

    internal static string Generate(Assembly assembly) =>
        Normalize(assembly.GeneratePublicApi(new ApiGeneratorOptions
        {
            // Build metadata differs between local and pipeline builds.
            ExcludeAttributes = ["System.Reflection.AssemblyMetadataAttribute"],
        }));

    private static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd() + "\n";

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ADAFSA.Sdk.Auth.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
