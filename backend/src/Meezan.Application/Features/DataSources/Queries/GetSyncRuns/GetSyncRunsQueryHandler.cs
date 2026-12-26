using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.DataSources.Queries.GetSyncRuns;

public sealed class GetSyncRunsQueryHandler(ISyncRunReadService runs) : IRequestHandler<GetSyncRunsQuery, ApiResponse<PageDto<SyncRunDto>>>
{
    public async Task<ApiResponse<PageDto<SyncRunDto>>> Handle(GetSyncRunsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<SyncRunDto>>.Success(
            await runs.GetAsync(request.Source, request.Status, request.From, request.To, request.Search, request.Page, request.PageSize, cancellationToken),
            Messages.Done);
}
