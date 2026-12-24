using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.FillFundHistory;

/// <summary>Adds the days we do not have. Prices that differ from ours are only reported, unless the admin asks to replace them.</summary>
public sealed record FillFundHistoryCommand(IReadOnlyList<string>? Codes = null, bool Overwrite = false) : IRequest<ApiResponse<SyncResultDto>>;
