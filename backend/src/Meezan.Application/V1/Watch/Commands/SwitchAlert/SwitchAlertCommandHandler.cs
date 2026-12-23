using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Watch.Commands.SwitchAlert;

public sealed class SwitchAlertCommandHandler(IUnitOfWork work, ICurrentUser currentUser) : IRequestHandler<SwitchAlertCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SwitchAlertCommand request, CancellationToken cancellationToken)
    {
        if (await work.Alerts.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } alert) return ApiResponse.NotFound(Messages.NotFound);

        alert.Switch(request.IsOn);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
