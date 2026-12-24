using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Commands.ImportGrowth;

public sealed record ImportGrowthCommand(ImportGrowthBody Body) : IRequest<ApiResponse<BulkResultDto>>;
