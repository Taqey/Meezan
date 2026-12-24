using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ChangePassword;

public sealed record ChangePasswordCommand(string Current, string Next) : IRequest<ApiResponse>;
