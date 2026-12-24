using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;

/// <summary>Today's price and returns. Null means every fund.</summary>
public sealed record RefreshFundPricesCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
