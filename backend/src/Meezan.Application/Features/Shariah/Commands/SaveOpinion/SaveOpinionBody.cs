using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Commands.SaveOpinion;

public sealed record SaveOpinionBody(OpinionState State, decimal? Percentage = null, string? Note = null);
