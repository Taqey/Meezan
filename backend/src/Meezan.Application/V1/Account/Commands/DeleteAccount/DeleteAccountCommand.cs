using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;

namespace Meezan.Application.V1.Account.Commands.DeleteAccount;

public sealed record DeleteAccountCommand(string Password) : IRequest<ApiResponse>, IChangesUserData;
