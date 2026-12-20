namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncHistory;

using MediatR;
using Meezan.Application.Common.Models.Response;

public record GetFundSyncHistoryQuery(int Page, int PageSize) : IRequest<ApiResponse<SyncHistoryResultDto>>;
