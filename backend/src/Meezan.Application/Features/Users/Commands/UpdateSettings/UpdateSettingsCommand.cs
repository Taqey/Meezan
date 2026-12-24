using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Common.Dtos;

namespace Meezan.Application.Features.Users.Commands.UpdateSettings;

public sealed record UpdateSettingsCommand(UserSettingsDto Body) : IRequest<ApiResponse<UserSettingsDto>>, IChangesUserData;
