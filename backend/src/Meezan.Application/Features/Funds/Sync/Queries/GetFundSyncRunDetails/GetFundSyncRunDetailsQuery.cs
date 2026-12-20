namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncRunDetails;

using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public record GetFundSyncRunDetailsQuery(int LogId) : IRequest<ApiResponse<List<FundSyncLogDetail>>>;
