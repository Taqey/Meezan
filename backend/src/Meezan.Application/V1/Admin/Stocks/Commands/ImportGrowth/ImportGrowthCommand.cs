using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Commands.ImportGrowth;

public sealed record ImportGrowthCommand(ImportGrowthBody Body) : IRequest<ApiResponse<BulkResultDto>>;
