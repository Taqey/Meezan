using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshShariah;

public sealed record RefreshShariahCommand : IRequest<ApiResponse<SyncResultDto>>;
