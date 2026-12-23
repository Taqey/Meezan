using Meezan.Application.Common.Interfaces.Caching.V1;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Meezan.Infrastructure.CachingV1.OutputCaching;

public static class MeezanOutputCacheExtensions
{
    private static readonly TimeSpan Short = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan Long = TimeSpan.FromMinutes(10);

    /// <summary>Call after AddMeezanStorage. The app also needs <c>UseOutputCache()</c>, after routing and authentication.</summary>
    public static IServiceCollection AddMeezanOutputCache(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            Add(options, OutputCachePolicies.Stocks, Short, _ => [CacheTags.Stocks]);
            Add(options, OutputCachePolicies.Stock, Short, http => [CacheTags.Stock(Route(http, "ticker"))]);
            Add(options, OutputCachePolicies.StockHistory, Long, http => [CacheTags.Stock(Route(http, "ticker"))]);
            Add(options, OutputCachePolicies.StockShariah, Long, http => [CacheTags.Shariah, CacheTags.Stock(Route(http, "ticker"))]);
            Add(options, OutputCachePolicies.Funds, Short, _ => [CacheTags.Funds]);
            Add(options, OutputCachePolicies.Fund, Short, http => [CacheTags.Fund(Route(http, "code"))]);
            Add(options, OutputCachePolicies.FundHistory, Long, http => [CacheTags.Fund(Route(http, "code"))]);
            Add(options, OutputCachePolicies.Overview, Short, _ => [CacheTags.Indices, CacheTags.Sectors, CacheTags.Stocks]);
            Add(options, OutputCachePolicies.Search, Short, _ => [CacheTags.Stocks, CacheTags.Funds]);
            Add(options, OutputCachePolicies.Assumptions, Long, _ => [CacheTags.Assumptions]);
            Add(options, OutputCachePolicies.Legal, Long, _ => [CacheTags.Legal]);
        });
        services.Replace(ServiceDescriptor.Singleton<IOutputCacheStore, AppCacheOutputStore>());
        return services;
    }

    private static void Add(OutputCacheOptions options, string name, TimeSpan duration, Func<HttpContext, IEnumerable<string>> tags) =>
        options.AddPolicy(name, new PublicReadPolicy(duration, tags));

    private static string Route(HttpContext http, string key) => http.GetRouteValue(key)?.ToString() ?? string.Empty;
}
