using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.UpdateSavings;

public sealed class UpdateSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateSavingsCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(UpdateSavingsCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        if (await work.Savings.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } account) return ApiResponse<IdDto>.NotFound(Messages.NotFound);

        account.Edit(body.Kind, body.Amount, body.Place, body.MaturesOn, body.Place == SavingsPlaces.MoneyMarket, time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(account.Id), Messages.Saved);
    }
}
