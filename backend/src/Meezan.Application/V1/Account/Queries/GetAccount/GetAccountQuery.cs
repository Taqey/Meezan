using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Queries.GetAccount;

public sealed record GetAccountQuery : IRequest<ApiResponse<AccountDto>>;
