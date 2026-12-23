using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshIndices;

public sealed record RefreshIndicesCommand : IRequest<ApiResponse<SyncResultDto>>;
