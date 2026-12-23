using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Commands.UpdateSettings;

public sealed record UpdateSettingsCommand(UserSettingsDto Body) : IRequest<ApiResponse<UserSettingsDto>>, IChangesUserData;
