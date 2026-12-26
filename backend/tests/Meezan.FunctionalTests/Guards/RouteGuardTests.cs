using Meezan.FunctionalTests.Support;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace Meezan.FunctionalTests.Guards;

public sealed partial class RouteGuardTests(ApiHost host) : ApiTest(host)
{
    private static readonly string[] Public = ["market", "legal", "assumptions", "academy", "auth"];

    [Fact]
    public void Every_path_of_the_contract_exists()
    {
        var known = Actions().Select(a => $"{a.HttpMethod} /{Shape(a.RelativePath!)}").ToHashSet();
        var written = File.ReadLines(Path.Combine(Repository.Root, "docs", "contract.md")).Where(line => PathRow().IsMatch(line)).SelectMany(ReadRow).Distinct().ToList();

        Assert.InRange(written.Count, 80, 200);
        Assert.Empty(written.Where(route => !known.Contains(route)));
    }

    [Fact]
    public void Only_market_academy_legal_assumptions_and_sign_in_are_open() =>
        Assert.Empty(Actions().Where(a => !Public.Contains(a.RelativePath!.Split('/')[2]) && !NeedsUser(a)).Select(a => a.RelativePath));

    [Fact]
    public void Admin_paths_need_the_admin_role() =>
        Assert.Empty(Actions().Where(a => a.RelativePath!.StartsWith("api/v1/admin", StringComparison.Ordinal) && !a.ActionDescriptor.EndpointMetadata.OfType<AuthorizeAttribute>().Any(x => x.Roles is not null && x.Roles.Split(',', StringSplitOptions.TrimEntries).Contains("Admin"))).Select(a => a.RelativePath));

    [Fact]
    public void Every_action_says_what_it_returns() =>
        Assert.Empty(Actions().Where(a => a.SupportedResponseTypes.All(r => r.StatusCode != 200) || a.SupportedResponseTypes.Any(r => r.StatusCode >= 400 && r.Type != typeof(ApiErrorResponse))).Select(a => a.RelativePath));

    private IEnumerable<ApiDescription> Actions() => Host.Services.GetRequiredService<IApiDescriptionGroupCollectionProvider>().ApiDescriptionGroups.Items.SelectMany(g => g.Items);

    private static bool NeedsUser(ApiDescription action) =>
        action.ActionDescriptor is ControllerActionDescriptor && action.ActionDescriptor.EndpointMetadata.OfType<AuthorizeAttribute>().Any();

    /// <summary>"GET, PUT `/me`" and "GET `/market/stocks/{ticker}`, `/chart?range`" both name several routes.</summary>
    private static IEnumerable<string> ReadRow(string line)
    {
        var cell = line.Split(" | ")[0].TrimStart('|', ' ');
        foreach (var part in cell.Split(';', StringSplitOptions.TrimEntries))
        {
            var methods = Method().Matches(part).Select(m => m.Value).ToList();
            var paths = Quoted().Matches(part).Select(m => m.Groups[1].Value.Split('?')[0]).ToList();
            var first = paths[0];
            foreach (var path in paths)
            {
                var full = path == first || path.StartsWith(first.Split('/')[1] is var area ? $"/{area}" : "", StringComparison.Ordinal) ? path : first + path;
                foreach (var method in methods) yield return $"{method} /{Shape("api/v1" + full)}";
            }
        }
    }

    private static string Shape(string path) => Parameter().Replace(path.Split('?')[0].TrimEnd('/'), "{}").TrimStart('/');

    [GeneratedRegex(@"^\| (GET|POST|PUT|DELETE)")]
    private static partial Regex PathRow();

    [GeneratedRegex(@"\b(GET|POST|PUT|DELETE)\b")]
    private static partial Regex Method();

    [GeneratedRegex("`(/[^`]*)`")]
    private static partial Regex Quoted();

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex Parameter();
}
