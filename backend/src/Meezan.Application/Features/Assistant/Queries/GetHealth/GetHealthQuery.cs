using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed record GetHealthQuery : IRequest<ApiResponse<HealthDto>>;
