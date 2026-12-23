using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Portfolio.Queries.GetPicks;

public sealed record GetPicksQuery : IRequest<ApiResponse<PicksDto>>;
