using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using ADAFSA.Sdk.Auth.Configuration;
using Xunit;

namespace ADAFSA.Sdk.Auth.UnitTests.Configuration;

public sealed partial class ConfigurationDocumentTests
{
    [Fact]
    public void Document_lists_exactly_the_settings_of_the_model()
    {
        var documented = DocumentedSettings();
        var model = new SortedSet<string>(StringComparer.Ordinal);
        Collect(typeof(AuthOptions), AuthOptions.SectionName, model);

        Assert.Empty(model.Except(documented));
        Assert.Empty(documented.Except(model));
    }

    private static SortedSet<string> DocumentedSettings()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ADAFSA.Sdk.Auth.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var text = File.ReadAllText(Path.Combine(directory.FullName, "docs", "configuration.md"));
        return new SortedSet<string>(SettingCell().Matches(text).Select(m => m.Groups[1].Value), StringComparer.Ordinal);
    }

    private static void Collect(Type type, string path, ISet<string> settings)
    {
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var name = $"{path}:{property.Name}";
            var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            var dictionary = propertyType.GetInterfaces().Append(propertyType)
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<,>));
            if (dictionary is not null)
            {
                Leaf(dictionary.GetGenericArguments()[1], $"{name}:<name>", settings);
            }
            else if (propertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(propertyType))
            {
                var item = propertyType.GetGenericArguments()[0];
                if (item == typeof(string))
                {
                    settings.Add(name);
                }
                else
                {
                    Collect(item, $"{name}:<n>", settings);
                }
            }
            else
            {
                Leaf(propertyType, name, settings);
            }
        }
    }

    private static void Leaf(Type type, string name, ISet<string> settings)
    {
        if (type.IsPrimitive || type == typeof(string) || type == typeof(decimal))
        {
            settings.Add(name);
        }
        else
        {
            Collect(type, name, settings);
        }
    }

    [GeneratedRegex(@"^\| `(Auth:[^`]+)` \|", RegexOptions.Multiline)]
    private static partial Regex SettingCell();
}
