namespace Meezan.Application.Features.Indices.Queries.GetIndexMembers;

public sealed record AdminIndexMemberDto(string Ticker, string Name, decimal? WeightPct);
