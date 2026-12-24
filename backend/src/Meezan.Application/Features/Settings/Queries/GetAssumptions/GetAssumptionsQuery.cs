using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Settings.Queries.GetAssumptions;

public sealed record GetAssumptionsQuery : IRequest<ApiResponse<AssumptionsDto>>;
