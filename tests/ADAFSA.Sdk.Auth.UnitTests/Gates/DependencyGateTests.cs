using System.Xml.Linq;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Gates;

public sealed class DependencyGateTests
{
    private const string CleanLock = """{ "version": 2, "dependencies": { "net10.0": { "Microsoft.Extensions.Options": { "type": "Direct" } } } }""";
    private const string PlainProject = """<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>""";

    public static TheoryData<string> Packables => new() { DependencyRules.Core, DependencyRules.AspNetCore, DependencyRules.TestKit };

    [Theory]
    [MemberData(nameof(Packables))]
    public void Packable_project_meets_every_dependency_rule(string project)
    {
        var folder = Path.Combine(RepositoryRoot(), "src", project);
        var csproj = File.ReadAllText(Path.Combine(folder, project + ".csproj"));
        var lockJson = File.ReadAllText(Path.Combine(folder, "packages.lock.json"));

        var violations = DependencyRules.NoGraph(project, lockJson)
            .Concat(DependencyRules.NoTestKit(project, csproj, lockJson))
            .Concat(DependencyRules.CoreWithoutWeb(project, csproj, lockJson));

        Assert.Empty(violations);
    }

    [Fact]
    public void Pipeline_packages_equal_the_packable_projects_of_the_solution()
    {
        var root = RepositoryRoot();
        var packable = XDocument.Load(Path.Combine(root, "ADAFSA.Sdk.Auth.slnx")).Descendants("Project")
            .Select(p => (string)p.Attribute("Path")!)
            .Where(path => XDocument.Load(Path.Combine(root, path)).Descendants("IsPackable").Any(e => e.Value == "true"));

        Assert.Empty(DependencyRules.PackagesMatchSolution(packable, File.ReadAllText(Path.Combine(root, "build", "azure-pipelines.yml"))));
    }

    [Fact]
    public void Transitive_Graph_package_is_named()
    {
        const string lockJson = """
            { "version": 2, "dependencies": { "net10.0": {
              "Some.Library": { "type": "Direct", "dependencies": { "Microsoft.Graph.Core": "3.0.0" } },
              "Microsoft.Graph.Core": { "type": "Transitive" } } } }
            """;

        Assert.Equal(["ADAFSA.Sdk.Auth.AspNetCore depends on Microsoft.Graph.Core."], DependencyRules.NoGraph(DependencyRules.AspNetCore, lockJson));
    }

    [Fact]
    public void Test_kit_reference_from_core_or_AspNetCore_fails()
    {
        const string csproj = """<Project><ItemGroup><ProjectReference Include="..\ADAFSA.Sdk.Auth.TestKit\ADAFSA.Sdk.Auth.TestKit.csproj" /></ItemGroup></Project>""";

        Assert.Single(DependencyRules.NoTestKit(DependencyRules.Core, csproj, CleanLock));
        Assert.Single(DependencyRules.NoTestKit(DependencyRules.AspNetCore, csproj, CleanLock));
        Assert.Empty(DependencyRules.NoTestKit(DependencyRules.TestKit, csproj, CleanLock));
    }

    [Theory]
    [InlineData("""<Project><ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /></ItemGroup></Project>""", CleanLock)]
    [InlineData(PlainProject, """{ "version": 2, "dependencies": { "net10.0": { "Microsoft.Identity.Web": { "type": "Direct" } } } }""")]
    [InlineData(PlainProject, """{ "version": 2, "dependencies": { "net10.0": { "Microsoft.AspNetCore.Http.Abstractions": { "type": "Transitive" } } } }""")]
    public void Core_with_ASP_NET_Core_or_Identity_Web_fails(string csproj, string lockJson)
    {
        Assert.NotEmpty(DependencyRules.CoreWithoutWeb(DependencyRules.Core, csproj, lockJson));
        Assert.Empty(DependencyRules.CoreWithoutWeb(DependencyRules.AspNetCore, csproj, lockJson));
    }

    [Fact]
    public void Package_list_and_solution_must_match_both_ways()
    {
        const string yaml = """
                packages:
                  - id: ADAFSA.Sdk.Auth
                    project: src/ADAFSA.Sdk.Auth/ADAFSA.Sdk.Auth.csproj
                  - id: ADAFSA.Sdk.Auth.Extra
                    project: src/ADAFSA.Sdk.Auth.Extra/ADAFSA.Sdk.Auth.Extra.csproj
            """;

        var violations = DependencyRules.PackagesMatchSolution(
            ["src/ADAFSA.Sdk.Auth/ADAFSA.Sdk.Auth.csproj", "src/ADAFSA.Sdk.Auth.TestKit/ADAFSA.Sdk.Auth.TestKit.csproj"], yaml).ToList();

        Assert.Equal(2, violations.Count);
        Assert.Contains(violations, v => v.StartsWith("src/ADAFSA.Sdk.Auth.TestKit/", StringComparison.Ordinal));
        Assert.Contains(violations, v => v.StartsWith("src/ADAFSA.Sdk.Auth.Extra/", StringComparison.Ordinal));
    }

    internal static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ADAFSA.Sdk.Auth.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
