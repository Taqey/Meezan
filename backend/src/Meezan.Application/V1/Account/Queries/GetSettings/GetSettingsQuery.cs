using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Queries.GetSettings;

public sealed record GetSettingsQuery : IRequest<ApiResponse<UserSettingsDto>>;
