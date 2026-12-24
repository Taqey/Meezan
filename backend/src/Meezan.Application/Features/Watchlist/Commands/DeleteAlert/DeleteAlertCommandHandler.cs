using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Watchlist.Commands.DeleteAlert;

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
