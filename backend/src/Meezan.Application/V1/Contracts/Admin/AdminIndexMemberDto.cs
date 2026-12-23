namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminIndexMemberDto(string Ticker, string Name, decimal? WeightPct);
