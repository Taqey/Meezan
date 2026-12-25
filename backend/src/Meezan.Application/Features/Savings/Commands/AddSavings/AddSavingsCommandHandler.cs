using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Savings.Common.Helpers;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Savings.Commands.AddSavings;

public sealed class AddSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddSavingsCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(AddSavingsCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var account = SavingsAccount.Create(currentUser.RequiredId(), body.Kind, body.Amount, body.Place, body.MaturesOn, body.Place == SavingsPlaces.MoneyMarket, time.UtcNow());
        if (!await work.TrySetGoldAsync(account, body, cancellationToken)) return ApiResponse<IdDto>.Failure(Messages.GoldPriceMissing, ErrorType.Unprocessable);

        work.Savings.Add(account);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(account.Id), Messages.Saved);
    }
}
