namespace Meezan.Application.Common.Interfaces.NoSql;

public sealed record NoSqlFundGraphNode(
    string Slug,
    string NameAr,
    string? ManagerAr,
    decimal? LatestNav,
    decimal? Return1Y,
    List<string> SimilarSlugs,
    int Depth = 0);
