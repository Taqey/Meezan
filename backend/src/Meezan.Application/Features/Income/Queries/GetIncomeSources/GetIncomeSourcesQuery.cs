using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Queries.GetIncomeSources;

public sealed record GetIncomeSourcesQuery : IRequest<ApiResponse<IReadOnlyList<IncomeSourceDto>>>;
