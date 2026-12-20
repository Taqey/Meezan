using Meezan.Application.Common.Interfaces.NoSql;

namespace Meezan.Application.Features.NoSqlMarket.Dtos;

public sealed record NoSqlSimilarFundsGraphDto(
    string Source,
    string Slug,
    int Depth,
    int Count,
    List<NoSqlFundGraphNode> Nodes);
