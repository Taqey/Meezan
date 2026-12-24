using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Common.Dtos;

namespace Meezan.Application.Features.Users.Queries.GetSettings;

public sealed record GetSettingsQuery : IRequest<ApiResponse<UserSettingsDto>>;
