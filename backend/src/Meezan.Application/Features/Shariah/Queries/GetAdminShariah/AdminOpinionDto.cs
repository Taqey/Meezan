using Meezan.Domain.Market;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariah;

public sealed record AdminOpinionDto(string Source, OpinionState State, decimal? Percentage, string? Note, DateOnly? SourceUpdatedOn, DateTime FetchedAt);
