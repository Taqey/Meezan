namespace Meezan.WebApi.Contracts.AdminShariahOpinions;

public sealed record UpsertOpinionRequest(string SourceKey, string? Status, decimal? Percentage, string? Note);
