using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Jobs.Interfaces;

namespace Meezan.Application.V1.Admin.Jobs.Commands.RunJob;

public sealed class RunJobCommandHandler(IJobRunner runner) : IRequestHandler<RunJobCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(RunJobCommand request, CancellationToken cancellationToken) => Task.FromResult(
        JobCatalog.Find(request.Name) is not { } job ? ApiResponse.NotFound(AdminMessages.JobUnknown)
        : !runner.IsOn ? ApiResponse.Conflict(AdminMessages.JobsOff)
        : runner.TryStart(job) ? ApiResponse.Success(AdminMessages.JobStarted)
        : ApiResponse.Conflict(AdminMessages.JobRunning));
}
