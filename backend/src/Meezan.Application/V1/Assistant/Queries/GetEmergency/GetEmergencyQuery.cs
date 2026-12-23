using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetEmergency;

public sealed record GetEmergencyQuery : IRequest<ApiResponse<EmergencyDto>>;
