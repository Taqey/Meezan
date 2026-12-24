using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Queries.GetSetup;

public sealed record GetSetupQuery : IRequest<ApiResponse<MoneySetupDto>>;
