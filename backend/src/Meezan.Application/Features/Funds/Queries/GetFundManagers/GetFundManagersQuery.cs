using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetFundManagers;

public sealed record GetFundManagersQuery : IRequest<ApiResponse<IReadOnlyList<AdminManagerDto>>>;
