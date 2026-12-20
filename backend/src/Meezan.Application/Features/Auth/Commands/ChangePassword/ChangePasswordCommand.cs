using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Auth.Commands.ChangePassword;

public sealed record ChangePasswordCommand(
    string? CurrentPassword,
    string? NewPassword) : IRequest<ApiResponse>;
