using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Savings.Common.Helpers;

namespace Meezan.Application.Features.Savings.Commands.UpdateSavings;

public sealed class UpdateSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateSavingsCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(UpdateSavingsCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        if (await work.Savings.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } account) return ApiResponse<IdDto>.NotFound(Messages.NotFound);

        account.Edit(body.Kind, body.Amount, body.Place, body.MaturesOn, body.Place == SavingsPlaces.MoneyMarket, time.UtcNow());
        if (!await work.TrySetGoldAsync(account, body, cancellationToken)) return ApiResponse<IdDto>.Failure(Messages.GoldPriceMissing, ErrorType.Unprocessable);

        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(account.Id), Messages.Saved);
    }
}
