namespace Meezan.Application.Features.Funds.Sync.Queries.GetLatestFundSyncRun;

using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public record GetLatestFundSyncRunQuery : IRequest<ApiResponse<FundSyncLog?>>;
