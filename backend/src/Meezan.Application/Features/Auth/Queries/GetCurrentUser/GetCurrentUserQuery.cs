using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery()
    : IRequest<AuthActionResult<AuthUserProfileDto>>;
