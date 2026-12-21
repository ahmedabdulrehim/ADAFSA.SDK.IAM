using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ADAFSA.Sdk.Auth.UnitTests.Gates;

/// <summary>Dependency rules of TASK-012 (FR-036, SPEC-AUTH-001 sections 9 and 16). Each returns its violations.</summary>
internal static partial class DependencyRules
{
    public const string Core = "ADAFSA.Sdk.Auth";
    public const string AspNetCore = "ADAFSA.Sdk.Auth.AspNetCore";
    public const string TestKit = "ADAFSA.Sdk.Auth.TestKit";

    /// <summary>No Microsoft Graph package, direct or transitive, in a packable project's lock file.</summary>
    public static IEnumerable<string> NoGraph(string project, string lockJson) =>
        Packages(lockJson)
            .Where(p => p.StartsWith("Microsoft.Graph", StringComparison.OrdinalIgnoreCase))
            .Select(p => $"{project} depends on {p}.");

    /// <summary>Core and AspNetCore never reference the test kit.</summary>
    public static IEnumerable<string> NoTestKit(string project, string csproj, string lockJson)
    {
        if (project == TestKit)
        {
            return [];
        }

        var referenced = ProjectReferences(csproj).Contains(TestKit, StringComparer.OrdinalIgnoreCase)
            || Packages(lockJson).Contains(TestKit, StringComparer.OrdinalIgnoreCase);
        return referenced ? [$"{project} references {TestKit}."] : [];
    }

    /// <summary>The core references neither ASP.NET Core nor Microsoft.Identity.Web.</summary>
    public static IEnumerable<string> CoreWithoutWeb(string project, string csproj, string lockJson)
    {
        if (project != Core)
        {
            return [];
        }

        var frameworks = XDocument.Parse(csproj).Descendants("FrameworkReference")
            .Select(e => (string?)e.Attribute("Include") ?? string.Empty);
        return frameworks.Concat(Packages(lockJson)).Concat(ProjectReferences(csproj))
            .Where(n => n.StartsWith("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase)
                || n.StartsWith("Microsoft.Identity.Web", StringComparison.OrdinalIgnoreCase)
                || n.Equals(AspNetCore, StringComparison.OrdinalIgnoreCase))
            .Select(n => $"{project} references {n}.");
    }

    /// <summary>The packable projects of the solution equal the package list of the pipeline entrypoint.</summary>
    public static IEnumerable<string> PackagesMatchSolution(IEnumerable<string> packableSolutionPaths, string pipelineYaml)
    {
        var listed = PackageProject().Matches(pipelineYaml).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        var packable = packableSolutionPaths.ToHashSet(StringComparer.Ordinal);
        return packable.Except(listed).Select(p => $"{p} is packable but not in build/azure-pipelines.yml.")
            .Concat(listed.Except(packable).Select(p => $"{p} is in build/azure-pipelines.yml but not a packable solution project."));
    }

    /// <summary>Package and project names in a lock file, direct and transitive.</summary>
    public static IEnumerable<string> Packages(string lockJson)
    {
        using var document = JsonDocument.Parse(lockJson);
        return document.RootElement.GetProperty("dependencies").EnumerateObject()
            .SelectMany(framework => framework.Value.EnumerateObject().Select(p => p.Name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static IEnumerable<string> ProjectReferences(string csproj) =>
        XDocument.Parse(csproj).Descendants("ProjectReference")
            .Select(e => Path.GetFileNameWithoutExtension(((string?)e.Attribute("Include") ?? string.Empty).Replace('\\', '/')));

    [GeneratedRegex(@"^\s*project:\s*(\S+)\s*$", RegexOptions.Multiline)]
    private static partial Regex PackageProject();
}
