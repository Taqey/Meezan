namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncSettings;

using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public record GetFundSyncSettingsQuery : IRequest<ApiResponse<FundSyncSettings>>;
