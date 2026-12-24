using Meezan.Application.V1.Contracts.Common;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Meezan.V1.Tests.Guards;

/// <summary>The C# records send and take exactly the fields of the TypeScript types the app is written against.</summary>
public sealed partial class ContractGuardTests
{
    private static readonly Dictionary<string, (string? Base, (string Name, bool IsOptional)[] Fields)> Interfaces = ReadInterfaces();

    public static TheoryData<string> Names => [.. Interfaces.Keys];

    [Theory]
    [MemberData(nameof(Names))]
    public void The_record_has_the_fields_of_the_type(string name)
    {
        var record = typeof(IdDto).Assembly.GetTypes().SingleOrDefault(t => t.Namespace?.StartsWith("Meezan.Application.V1.Contracts", StringComparison.Ordinal) == true && t.Name.Split('`')[0] == name);
        Assert.True(record is not null, $"{name} has no C# record.");

        var expected = Fields(name).OrderBy(f => f.Name).ToList();
        var actual = record.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => (Name: JsonNamingPolicy.CamelCase.ConvertName(p.Name), IsOptional: IsNullable(p))).OrderBy(f => f.Name).ToList();

        Assert.Equal(expected.Select(f => f.Name), actual.Select(f => f.Name));
        Assert.Equal(expected.Where(f => f.IsOptional).Select(f => f.Name), actual.Where(f => f.IsOptional).Select(f => f.Name));
    }

    private static IEnumerable<(string Name, bool IsOptional)> Fields(string name)
    {
        var (parent, fields) = Interfaces[name];
        return parent is null ? fields : Fields(parent).Concat(fields);
    }

    private static bool IsNullable(PropertyInfo property) => new NullabilityInfoContext().Create(property).ReadState == NullabilityState.Nullable;

    private static Dictionary<string, (string?, (string, bool)[])> ReadInterfaces()
    {
        var result = new Dictionary<string, (string?, (string, bool)[])>();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(Repository.Root, "packages", "core", "src", "contracts"), "*.ts", SearchOption.AllDirectories))
        {
            var match = Interface().Match(File.ReadAllText(file).ReplaceLineEndings("\n"));
            if (!match.Success) continue;
            var fields = Field().Matches(match.Groups["body"].Value).Select(f => (f.Groups["name"].Value, f.Groups["optional"].Length > 0 || f.Groups["type"].Value.Contains("| null"))).ToArray();
            result[match.Groups["name"].Value] = (match.Groups["base"].Success ? match.Groups["base"].Value : null, fields);
        }

        return result;
    }

    [GeneratedRegex(@"export interface (?<name>\w+)(<T>)?( extends (?<base>\w+))? \{(?<body>.*)\n\}", RegexOptions.Singleline)]
    private static partial Regex Interface();

    [GeneratedRegex(@"^  (?<name>\w+)(?<optional>\??): (?<type>.*);$", RegexOptions.Multiline)]
    private static partial Regex Field();
}
