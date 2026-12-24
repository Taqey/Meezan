using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;

/// <summary>The days we miss, and nothing else about a fund. Price, change, returns and rank follow from the stored prices. Null means every fund.</summary>
public sealed record RefreshFundPricesCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
