using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.VerifyEmail;

public sealed record VerifyEmailCommand(VerifyCodeBody Body) : IRequest<ApiResponse<SessionDto>>;
