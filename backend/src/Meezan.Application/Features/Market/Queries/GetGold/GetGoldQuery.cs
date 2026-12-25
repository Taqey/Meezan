using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Market.Queries.GetGold;

public sealed record GetGoldQuery : IRequest<ApiResponse<GoldDto>>;
