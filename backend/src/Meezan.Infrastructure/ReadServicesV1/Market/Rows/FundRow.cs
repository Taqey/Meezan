using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;
using Meezan.Infrastructure.ReadServicesV1.Common;

namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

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
        Logo = Logo, Price = Price, ChangePct = ChangePct, Return1Y = Return1Y, Return3Y = Return3Y, Risk = RiskLevel, MaxDrawdown = MaxDrawdown,
        Volatility = Volatility, Size = Size, Fee = Fee, Minimum = Minimum, StartYear = InceptionOn?.Year,
    };
}
