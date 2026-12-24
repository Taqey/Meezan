using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Jobs.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs.Queries.GetJobs;

public sealed class GetJobsQueryHandler(ISystemAdminReadService system) : IRequestHandler<GetJobsQuery, ApiResponse<IReadOnlyList<JobDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<JobDto>>> Handle(GetJobsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<JobDto>>.Success(await system.GetJobsAsync(cancellationToken), Messages.Done);
}
