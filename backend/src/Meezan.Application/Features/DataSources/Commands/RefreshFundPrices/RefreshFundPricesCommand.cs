using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;

/// <summary>The latest price of each fund with its own day, and nothing else about it. Price, change, returns and rank follow from the stored prices. Null means every fund.</summary>
public sealed record RefreshFundPricesCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
