using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.Refresh;

public sealed record RefreshCommand(string RefreshToken) : IRequest<ApiResponse<SessionDto>>;
