using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Domain.Enums.Shariah;
using System.Text.Json;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

public static class StockFacets
{
    public static StockFacetsDto Count(IReadOnlyList<StockCard> stocks, StockQuery query, IReadOnlyList<IndexRowDto> indices, IReadOnlyList<SectorRowDto> sectors)
    {
        var bySize = StockFilter.Apply(stocks, query with { Size = null }).Select(StockFilter.SizeOf).OfType<SizeBand>().CountBy(key => key).ToDictionary();
        var byFair = StockFilter.Apply(stocks, query with { Fair = null }).Select(StockFilter.FairOf).OfType<FairFilter>().CountBy(key => key).ToDictionary();
        var byProfit = StockFilter.Apply(stocks, query with { Profit = null }).Select(StockFilter.ProfitOf).OfType<ProfitFilter>().CountBy(key => key).ToDictionary();
        var byIndex = StockFilter.Apply(stocks, query with { Index = null }).SelectMany(s => s.Indices).CountBy(code => code).ToDictionary();
        var bySector = StockFilter.Apply(stocks, query with { SectorId = null }).Where(s => s.SectorId is not null).CountBy(s => s.SectorId!.Value).ToDictionary();
        var here = StockFilter.Apply(stocks, query with { Size = null, Fair = null, Profit = null }).ToList();

        return new(
            StockFilter.Apply(stocks, query with { Shariah = null }).Count(s => s.Shariah == ShariahState.Compliant),
            [.. Enum.GetValues<SizeBand>().Select(size => Facet(size, bySize.GetValueOrDefault(size)))],
            [.. Enum.GetValues<FairFilter>().Select(fair => Facet(fair, byFair.GetValueOrDefault(fair)))],
            [.. Enum.GetValues<ProfitFilter>().Select(profit => Facet(profit, byProfit.GetValueOrDefault(profit)))],
            [.. indices.Select(i => new FacetDto(i.Code, byIndex.GetValueOrDefault(i.Code), i.Name))],
            [.. sectors.Select(s => new FacetDto(s.Id.ToString(), bySector.GetValueOrDefault(s.Id), s.Name)).OrderByDescending(f => f.Count)],
            here.Count(s => s.GapPct is null),
            here.Count(s => s.Pe is null),
            here.Count(s => StockFilter.SizeOf(s) is null),
            here.Count(s => s.Eps is null));
    }

    private static FacetDto Facet<T>(T key, int count) where T : struct, Enum => new(JsonNamingPolicy.CamelCase.ConvertName(key.ToString()), count);
}
