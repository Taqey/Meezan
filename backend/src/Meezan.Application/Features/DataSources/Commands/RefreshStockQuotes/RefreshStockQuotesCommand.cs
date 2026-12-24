using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

/// <param name="Tickers">Null means every active stock.</param>
public sealed record RefreshStockQuotesCommand(IReadOnlyList<string>? Tickers = null) : IRequest<ApiResponse<SyncResultDto>>;
