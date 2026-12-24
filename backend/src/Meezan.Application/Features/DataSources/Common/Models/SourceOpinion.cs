using Meezan.Domain.Market;

namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record SourceOpinion(string Source, OpinionState State, decimal? Percentage, string? Note, string? DocumentUrl, DateOnly? UpdatedOn);
