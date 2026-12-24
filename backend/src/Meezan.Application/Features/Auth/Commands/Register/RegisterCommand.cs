using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(RegisterBody Body) : IRequest<ApiResponse>;
