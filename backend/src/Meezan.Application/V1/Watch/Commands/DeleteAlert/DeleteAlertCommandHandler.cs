using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Watch.Commands.DeleteAlert;

public sealed class DeleteAlertCommandHandler(IUnitOfWork work, ICurrentUser currentUser) : IRequestHandler<DeleteAlertCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteAlertCommand request, CancellationToken cancellationToken)
    {
        if (await work.Alerts.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } alert) return ApiResponse.NotFound(Messages.NotFound);

        work.Alerts.Remove(alert);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
