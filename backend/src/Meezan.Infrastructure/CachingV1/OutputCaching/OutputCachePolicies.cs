namespace Meezan.Infrastructure.CachingV1.OutputCaching;

/// <summary>Names for <c>[OutputCache(PolicyName = ...)]</c>. Public, anonymous GETs only; the ticker or code comes from the route.</summary>
public static class OutputCachePolicies
{
    /// <summary>Stock lists, facets and sector medians: 1 minute.</summary>
    public const string Stocks = "v1-stocks";

    /// <summary>One stock, route value <c>ticker</c>: 1 minute.</summary>
    public const string Stock = "v1-stock";

    /// <summary>Chart of one stock: 10 minutes.</summary>
    public const string StockHistory = "v1-stock-history";

    /// <summary>Shariah report of one stock: 10 minutes.</summary>
    public const string StockShariah = "v1-stock-shariah";

    /// <summary>Fund lists and the category tree with its counts: 1 minute.</summary>
    public const string Funds = "v1-funds";

    /// <summary>One fund, route value <c>code</c>: 1 minute.</summary>
    public const string Fund = "v1-fund";

    /// <summary>Chart or description of one fund: 10 minutes.</summary>
    public const string FundHistory = "v1-fund-history";

    /// <summary>Indices, sectors and maps: 1 minute.</summary>
    public const string Overview = "v1-overview";

    /// <summary>Search over stocks and funds: 1 minute.</summary>
    public const string Search = "v1-search";

    /// <summary>10 minutes.</summary>
    public const string Assumptions = "v1-assumptions";

    /// <summary>10 minutes.</summary>
    public const string Legal = "v1-legal";
}
