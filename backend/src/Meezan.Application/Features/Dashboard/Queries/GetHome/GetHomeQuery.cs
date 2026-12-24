using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

public sealed record GetHomeQuery : IRequest<ApiResponse<HomeDto>>;
