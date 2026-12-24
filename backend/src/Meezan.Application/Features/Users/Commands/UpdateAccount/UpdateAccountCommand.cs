using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Commands.UpdateAccount;

public sealed record UpdateAccountCommand(UpdateAccountBody Body) : IRequest<ApiResponse>, IChangesUserData;
