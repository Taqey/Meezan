using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyResetCode;

public sealed record VerifyResetCodeCommand(VerifyCodeBody Body) : IRequest<ApiResponse<ResetTokenDto>>;
