using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetFund;
using Meezan.Application.Features.Market.Common.Dtos;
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
    public decimal? ReturnYtd { get; init; }
    public decimal? Return3M { get; init; }
    public decimal? Return6M { get; init; }
    public decimal? Fee { get; init; }
    public decimal? Score { get; init; }
    public decimal? Price { get; init; }
    public DateOnly? PriceOn { get; init; }
    public decimal? ChangePct { get; init; }
    public string? CategoryName { get; init; }
    public string Manager { get; init; } = string.Empty;
    public string Currency { get; init; } = string.Empty;

    public FundCard ToCard() => new(Code, NameAr, NameEn, Logo, Category, IsShariah, TracksIndex, ReturnYtd, Fee, Score);

    public FundDetailDto ToDetail(IReadOnlyList<ChartRange> ranges) => new(Code, ReadSql.IsEnglish ? NameEn : NameAr, CategoryName ?? "", Manager, Currency, IsShariah, ranges)
    {
        Logo = Logo,
        Price = Price,
        ChangePct = ChangePct,
        ReturnYtd = ReturnYtd,
        Return3M = Return3M,
        Return6M = Return6M,
        PriceOn = PriceOn,
        Fee = Fee,
    };
}
