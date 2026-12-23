using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public sealed record SourceOpinion(string Source, OpinionState State, decimal? Percentage, string? Note, string? DocumentUrl, DateOnly? UpdatedOn);
