using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Commands.UpdateAccount;

public sealed record UpdateAccountCommand(PersonalDetailsDto Body) : IRequest<ApiResponse>, IChangesUserData;
