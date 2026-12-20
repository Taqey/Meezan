using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncStatus;

public sealed record GetFundSyncStatusQuery : IRequest<ApiResponse<FundSyncStatusDto>>;
