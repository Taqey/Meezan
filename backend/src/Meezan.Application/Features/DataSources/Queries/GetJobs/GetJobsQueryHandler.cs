using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.DataSources.Queries.GetJobs;

public sealed class GetJobsQueryHandler(ISystemAdminReadService system) : IRequestHandler<GetJobsQuery, ApiResponse<IReadOnlyList<JobDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<JobDto>>> Handle(GetJobsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<JobDto>>.Success(await system.GetJobsAsync(cancellationToken), Messages.Done);
}
