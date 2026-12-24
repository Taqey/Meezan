using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record SourceOpinion(string Source, OpinionState State, decimal? Percentage, string? Note, string? DocumentUrl, DateOnly? UpdatedOn);
