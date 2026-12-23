using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Admin.Jobs.Commands.UpdateJob;

public sealed class UpdateJobCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<UpdateJobCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
    {
        if (JobCatalog.Find(request.Name) is not { } definition) return ApiResponse.NotFound(AdminMessages.JobUnknown);

        var job = await work.System.GetJobAsync(request.Name, cancellationToken);
        var before = job is null ? null : new { job.IsEnabled, job.Schedule };
        if (job is null) work.System.Add(job = new JobSetting { Name = definition.Name, Schedule = definition.DefaultSchedule });
        (job.IsEnabled, job.Schedule) = (request.Body.IsEnabled, request.Body.Schedule ?? job.Schedule);
        (job.UpdatedAt, job.UpdatedBy) = (time.UtcNow(), user.UserId);
        work.RecordChange(user, time.UtcNow(), AuditEntities.Job, job.Name, before, new { job.IsEnabled, job.Schedule });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
