using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetFund;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Domain.Enums.Funds;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class FundRow
{
    public string Code { get; init; } = string.Empty;
    public string NameAr { get; init; } = string.Empty;
    public string NameEn { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public string Category { get; init; } = string.Empty;
    public bool IsShariah { get; init; }
    public bool TracksIndex { get; init; }
    public decimal? Return1Y { get; init; }
    public decimal? Return3Y { get; init; }
    public decimal? MaxDrawdown { get; init; }
    public decimal? Fee { get; init; }
    public decimal? Size { get; init; }
    public decimal? Score { get; init; }
    public decimal? Price { get; init; }
    public DateOnly? PriceOn { get; init; }
    public string? Return1YSource { get; init; }
    public string? Return3YSource { get; init; }
    public decimal? ChangePct { get; init; }
    public string? CategoryName { get; init; }
    public string Manager { get; init; } = string.Empty;
    public string Currency { get; init; } = string.Empty;
    public int? RiskLevel { get; init; }
    public decimal? Volatility { get; init; }
    public string? Minimum { get; init; }
    public DateOnly? InceptionOn { get; init; }

    public FundCard ToCard() => new(Code, NameAr, NameEn, Logo, Category, IsShariah, TracksIndex, Return1Y, Return3Y, MaxDrawdown, Fee, Size, Score);

    public FundDetailDto ToDetail(IReadOnlyList<ChartRange> ranges) => new(Code, ReadSql.IsEnglish ? NameEn : NameAr, CategoryName ?? "", Manager, Currency, IsShariah, ranges)
    {
        Logo = Logo,
        Price = Price,
        ChangePct = ChangePct,
        Return1Y = Return1Y,
        Return3Y = Return3Y,
        PriceOn = PriceOn,
        Return1YSource = Source(Return1YSource),
        Return3YSource = Source(Return3YSource),
        Risk = RiskLevel,
        MaxDrawdown = MaxDrawdown,
        Volatility = Volatility,
        Size = Size,
        Fee = Fee,
        Minimum = Minimum,
        StartYear = InceptionOn?.Year,
    };

    private static ReturnSource? Source(string? text) => text is null ? null : WireEnums.Parse<ReturnSource>(text);
}
