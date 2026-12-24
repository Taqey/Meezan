using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Commands.UpdateManager;

public sealed record UpdateManagerCommand(string Code, SaveManagerBody Body) : IRequest<ApiResponse>;
