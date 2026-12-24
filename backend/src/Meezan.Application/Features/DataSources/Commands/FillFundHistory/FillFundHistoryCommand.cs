using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.FillFundHistory;

/// <summary>Started by an admin only. Adds the days we do not have. Prices that differ from ours are only reported, unless the admin asks to replace them.</summary>
public sealed record FillFundHistoryCommand(IReadOnlyList<string> Codes, bool Overwrite = false) : IRequest<ApiResponse<SyncResultDto>>;
