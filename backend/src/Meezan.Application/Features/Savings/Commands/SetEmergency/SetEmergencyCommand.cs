using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.SetEmergency;

/// <summary>The user says what is already in the emergency fund.</summary>
public sealed record SetEmergencyCommand(decimal Amount) : IRequest<ApiResponse>, IChangesUserData;
