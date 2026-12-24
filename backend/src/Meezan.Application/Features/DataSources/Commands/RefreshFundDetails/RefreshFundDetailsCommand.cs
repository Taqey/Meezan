using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;

/// <summary>Names, scores, descriptions, similar funds and the automatic category. It takes long, so each fund is saved on its own.</summary>
public sealed record RefreshFundDetailsCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
