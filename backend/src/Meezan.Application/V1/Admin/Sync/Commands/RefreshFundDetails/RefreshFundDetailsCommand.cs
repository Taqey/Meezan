using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshFundDetails;

/// <summary>Names, scores, descriptions, similar funds and the automatic category. It takes long, so each fund is saved on its own.</summary>
public sealed record RefreshFundDetailsCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
