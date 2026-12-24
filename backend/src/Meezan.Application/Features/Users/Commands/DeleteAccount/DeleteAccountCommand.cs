using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Commands.DeleteAccount;

public sealed record DeleteAccountCommand(string Password) : IRequest<ApiResponse>, IChangesUserData;
