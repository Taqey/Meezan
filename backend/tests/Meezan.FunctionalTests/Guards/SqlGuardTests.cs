using System.Text.RegularExpressions;

namespace Meezan.FunctionalTests.Guards;

public sealed partial class SqlGuardTests
{
    [Fact]
    public void Queries_name_their_columns() =>
        Assert.Empty(ReadServiceFiles().Where(f => SelectAll().IsMatch(File.ReadAllText(f))).Select(Path.GetFileName));

    [Fact]
    public void Read_services_never_touch_entity_framework() =>
        Assert.Empty(ReadServiceFiles().Where(f => EntityFramework().IsMatch(File.ReadAllText(f))).Select(Path.GetFileName));

    [Fact]
    public void Values_go_in_as_parameters_not_into_the_text() =>
        Assert.Empty(ReadServiceFiles().Where(f => BuiltSql().IsMatch(File.ReadAllText(f))).Select(Path.GetFileName));

    private static IEnumerable<string> ReadServiceFiles() => Repository.Sources("backend", "src", "Meezan.Infrastructure", "Persistence", "Sql", "ReadServices");

    [GeneratedRegex(@"SELECT\s+(TOP\s*\(\w+\)\s+)?(\w+\.)?\*", RegexOptions.IgnoreCase)]
    private static partial Regex SelectAll();

    [GeneratedRegex(@"DbContext|EntityFrameworkCore|Repository\b")]
    private static partial Regex EntityFramework();

    /// <summary>A constant can only be built from constants, so it is safe.</summary>
    [GeneratedRegex(@"(?<!const string \w+ = )\$+""+\s*(SELECT|WITH|DECLARE)\b", RegexOptions.IgnoreCase)]
    private static partial Regex BuiltSql();
}
