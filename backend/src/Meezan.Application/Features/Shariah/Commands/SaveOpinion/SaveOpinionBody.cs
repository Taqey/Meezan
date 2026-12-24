using Meezan.Domain.Market;

namespace Meezan.Application.Features.Shariah.Commands.SaveOpinion;

public sealed record SaveOpinionBody(OpinionState State, decimal? Percentage = null, string? Note = null);
