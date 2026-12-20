using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetTwoFactorStatus;

public sealed record GetTwoFactorStatusQuery()
    : IRequest<AuthActionResult<TwoFactorStatusDto>>;
