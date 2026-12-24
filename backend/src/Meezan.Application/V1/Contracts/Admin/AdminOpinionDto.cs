using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminOpinionDto(string Source, OpinionState State, decimal? Percentage, string? Note, DateOnly? SourceUpdatedOn, DateTime FetchedAt);
