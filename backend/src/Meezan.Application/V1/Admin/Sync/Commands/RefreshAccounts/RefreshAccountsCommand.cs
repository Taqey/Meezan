using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshAccounts;

/// <summary>Earnings, book value and share count from every company's page. Takes many minutes, so it only runs as a job.</summary>
public sealed record RefreshAccountsCommand : IRequest<ApiResponse<SyncResultDto>>;
