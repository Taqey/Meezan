using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Watch.Helpers;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Watch.Commands.AddAlert;

public sealed class AddAlertCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddAlertCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(AddAlertCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        if (await WatchedItems.FindAsync(work, body.Kind, body.Code, cancellationToken) is not { } id) return ApiResponse<IdDto>.NotFound(Messages.NotFound);

        var alert = body.Kind == FavouriteKind.Stock ? Alert.OfStock(userId, id, body.Rule, body.Threshold, now) : Alert.OfFund(userId, id, body.Rule, body.Threshold, now);
        work.Alerts.Add(alert);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(alert.Id), Messages.Saved);
    }
}
