using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SaveOpinionBody(OpinionState State, decimal? Percentage = null, string? Note = null);
