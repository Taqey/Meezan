using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Sync.Queries.GetSyncRuns;

public sealed record GetSyncRunsQuery(string? Source, int Page = 1, int PageSize = 20) : IRequest<ApiResponse<PageDto<SyncRunDto>>>;
