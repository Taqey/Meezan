using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Common.Dtos;

namespace Meezan.Application.Features.Users.Queries.GetAccount;

public sealed record GetAccountQuery : IRequest<ApiResponse<AccountDto>>;
