using Meezan.Application.Common.Interfaces.NoSql;

namespace Meezan.Application.Features.NoSqlMarket.Dtos;

public sealed record NoSqlFundHistoryDto(
    string Source,
    string Slug,
    string Range,
    int Count,
    List<NoSqlNavPoint> Points);
