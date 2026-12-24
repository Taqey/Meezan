using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Queries.GetSyncRuns;

public sealed record GetSyncRunsQuery(string? Source, int Page = 1, int PageSize = 20) : IRequest<ApiResponse<PageDto<SyncRunDto>>>;
