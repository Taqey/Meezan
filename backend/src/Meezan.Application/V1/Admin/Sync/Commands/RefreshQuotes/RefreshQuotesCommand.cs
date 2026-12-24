using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshQuotes;

/// <param name="Tickers">Null means every active stock.</param>
public sealed record RefreshQuotesCommand(IReadOnlyList<string>? Tickers = null) : IRequest<ApiResponse<SyncResultDto>>;
