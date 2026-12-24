using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Portfolio.Common.Dtos;

namespace Meezan.Application.Features.Portfolio.Queries.GetPicks;

public sealed record GetPicksQuery : IRequest<ApiResponse<PicksDto>>;
