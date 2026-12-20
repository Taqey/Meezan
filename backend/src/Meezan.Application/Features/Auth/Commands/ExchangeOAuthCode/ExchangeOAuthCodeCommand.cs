using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ExchangeOAuthCode;

public sealed record ExchangeOAuthCodeCommand(string Code) : IRequest<AuthSessionResultDto?>;
