using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Market.DTOs;

namespace Meezan.Application.Features.Market.Queries.GetPublicOverview;

public sealed record GetPublicOverviewQuery : IRequest<ApiResponse<PublicOverviewDto>>;
