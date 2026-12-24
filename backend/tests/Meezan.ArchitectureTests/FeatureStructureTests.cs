using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Stocks;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.WebApi.Controllers;
using NetArchTest.Rules;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Meezan.ArchitectureTests;

/// <summary>Where a file goes. CLAUDE.md §7 has the same rules in words.</summary>
public sealed partial class FeatureStructureTests
{
    private const string Features = "Meezan.Application.Features.";
    private static readonly Assembly Application = typeof(ApiResponse).Assembly;
    private static readonly Type[] Requests = [.. Application.GetTypes().Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IBaseRequest).IsAssignableFrom(t))];

    [Fact]
    public void Every_operation_has_a_folder_of_its_own_under_commands_or_queries() =>
        Assert.Empty(Requests.Where(t => !IsInPlace(t)).Select(t => t.FullName));

    [Fact]
    public void A_feature_never_uses_an_operation_of_another()
    {
        var operations = Requests.Select(t => t.Namespace!).Distinct().ToArray();
        var problems = from feature in operations.Select(FeatureOf).Distinct()
                       let result = Types.InAssembly(Application).That().ResideInNamespace(Features + feature).ShouldNot()
                           .HaveDependencyOnAny([.. operations.Where(o => FeatureOf(o) != feature).Select(o => o + ".")]).GetResult()
                       where !result.IsSuccessful
                       from name in result.FailingTypeNames
                       select name;
        Assert.Empty(problems);
    }

    [Fact]
    public void The_namespace_is_the_folder()
    {
        var root = SourceFolder();
        var problems = from file in SourceFiles(root)
                       let match = Namespace().Match(File.ReadAllText(file))
                       where match.Success && match.Groups[1].Value != Path.GetRelativePath(root, Path.GetDirectoryName(file)!).Replace(Path.DirectorySeparatorChar, '.')
                       select Path.GetRelativePath(root, file);
        Assert.Empty(problems);
    }

    [Fact]
    public void The_version_is_only_in_the_route() =>
        Assert.Empty(new[] { typeof(Stock), typeof(ApiResponse), typeof(MeezanDbContext), typeof(StocksController) }
            .SelectMany(t => t.Assembly.GetTypes()).Where(t => Version().IsMatch(t.FullName!)).Select(t => t.FullName));

    [Fact]
    public void Only_the_catalog_knows_the_sites()
    {
        var root = SourceFolder();
        Assert.Empty(SourceFiles(root)
            .Where(f => !f.Contains("OldSchema") && !f.EndsWith("DataProviders.cs", StringComparison.Ordinal) && Site().IsMatch(File.ReadAllText(f)))
            .Select(f => Path.GetRelativePath(root, f)));
    }

    private static bool IsInPlace(Type request)
    {
        var match = Operation().Match(request.FullName!);
        return match.Success && match.Groups["name"].Value == match.Groups["folder"].Value && match.Groups["kind"].Value.StartsWith(match.Groups["suffix"].Value[..3], StringComparison.Ordinal);
    }

    private static string FeatureOf(string name) => name[Features.Length..].Split('.')[0];

    private static IEnumerable<string> SourceFiles(string root) =>
        Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj" or "Migrations"));

    private static string SourceFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Meezan.slnx"))) return Path.Combine(folder.FullName, "src");
        }

        throw new DirectoryNotFoundException("backend/src");
    }

    [GeneratedRegex(@"^Meezan\.Application\.Features\.\w+\.(?<kind>Commands|Queries)\.(?<folder>\w+)\.(?<name>\w+?)(?<suffix>Command|Query)$")]
    private static partial Regex Operation();

    [GeneratedRegex(@"^\s*namespace\s+([\w.]+)", RegexOptions.Multiline)]
    private static partial Regex Namespace();

    /// <summary>Thndr and Musaffa are not here: they are Shariah opinions the user reads, not places we take prices from.</summary>
    [GeneratedRegex(@"snduk|\bstarta|trading.?view|mubasher", RegexOptions.IgnoreCase)]
    private static partial Regex Site();

    [GeneratedRegex(@"V\d+\b")]
    private static partial Regex Version();
}
