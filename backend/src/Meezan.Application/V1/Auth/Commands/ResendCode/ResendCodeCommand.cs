using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Auth.Commands.ResendCode;

public sealed record ResendCodeCommand(string Email) : IRequest<ApiResponse>;
