using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

public sealed record GetEmergencyQuery : IRequest<ApiResponse<EmergencyDto>>;
