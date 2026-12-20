using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Indices.DTOs;

namespace Meezan.Application.Features.Market.DTOs;

public sealed record PublicOverviewDto(
    int TotalFunds,
    int ShariahFunds,
    int TotalStocks,
    int ShariahStocks,
    int TotalIndices,
    List<FundListItemDto> TopFunds,
    List<IndexSummaryDto> Indices);
