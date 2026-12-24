namespace Meezan.Application.Features.Indices.Queries.GetMembers;

public sealed record AdminIndexMemberDto(string Ticker, string Name, decimal? WeightPct);
