using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Sync.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Sync.Queries.GetSyncRuns;

public sealed class GetSyncRunsQueryHandler(ISyncRunReadService runs) : IRequestHandler<GetSyncRunsQuery, ApiResponse<PageDto<SyncRunDto>>>
{
    public async Task<ApiResponse<PageDto<SyncRunDto>>> Handle(GetSyncRunsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<SyncRunDto>>.Success(await runs.GetAsync(request.Source, request.Page, request.PageSize, cancellationToken), Messages.Done);
}
