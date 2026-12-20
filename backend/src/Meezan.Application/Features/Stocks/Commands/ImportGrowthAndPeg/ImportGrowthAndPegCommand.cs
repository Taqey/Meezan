using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.ImportGrowthAndPeg;

public sealed record ImportGrowthAndPegCommand(List<GrowthPegImportRowDto> Rows)
    : IRequest<ApiResponse<GrowthPegImportResultDto>>;
