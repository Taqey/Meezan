using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.FillFundGaps;

public sealed record FillFundGapsCommand(IReadOnlyList<string>? Codes = null) : IRequest<ApiResponse<SyncResultDto>>;
