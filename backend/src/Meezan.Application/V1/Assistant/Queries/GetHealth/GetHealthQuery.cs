using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetHealth;

public sealed record GetHealthQuery : IRequest<ApiResponse<HealthDto>>;
