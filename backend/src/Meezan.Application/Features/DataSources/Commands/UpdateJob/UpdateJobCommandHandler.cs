using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Platform;

namespace Meezan.Application.Features.DataSources.Commands.UpdateJob;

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
