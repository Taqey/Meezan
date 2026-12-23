using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Auth.Commands.ChangePassword;

public sealed record ChangePasswordCommand(string Current, string Next) : IRequest<ApiResponse>;
