using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.FillStockHistory;

/// <summary>Adds the daily closes we do not have. Closes that differ from ours are only reported, unless the admin asks to replace them.</summary>
/// <param name="Tickers">Null means every active stock.</param>
public sealed record FillStockHistoryCommand(IReadOnlyList<string>? Tickers = null, bool Overwrite = false) : IRequest<ApiResponse<SyncResultDto>>;
