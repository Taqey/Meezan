using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Market;

public sealed record ShariahOpinionDto(
    string Source,
    OpinionState State,
    string? Note = null);
