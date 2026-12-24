using MediatR;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Jobs;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RunJob;

public sealed class RunJobCommandHandler(IJobRunner runner) : IRequestHandler<RunJobCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(RunJobCommand request, CancellationToken cancellationToken) => Task.FromResult(
        JobCatalog.Find(request.Name) is not { } job ? ApiResponse.NotFound(AdminMessages.JobUnknown)
        : !runner.IsOn ? ApiResponse.Conflict(AdminMessages.JobsOff)
        : runner.TryStart(job) ? ApiResponse.Success(AdminMessages.JobStarted)
        : ApiResponse.Conflict(AdminMessages.JobRunning));
}
