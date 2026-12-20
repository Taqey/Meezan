using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Queries.GetUserHoldings;

public sealed record GetUserHoldingsQuery() : IRequest<ApiResponse<PaginationDto<UserHoldingDto>>>;
