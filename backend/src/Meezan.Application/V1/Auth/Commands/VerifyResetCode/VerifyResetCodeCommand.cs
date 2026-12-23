using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.VerifyResetCode;

public sealed record VerifyResetCodeCommand(VerifyCodeBody Body) : IRequest<ApiResponse<ResetTokenDto>>;
