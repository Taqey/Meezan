using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Queries.GetStockShariah;

public sealed record ShariahOpinionDto(
    string Source,
    OpinionState State,
    string? Note = null);
