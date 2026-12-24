using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Savings.Common.Helpers;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Commands.AddPurchase;

public sealed class AddPurchaseCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddPurchaseCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(AddPurchaseCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        var kind = body.Bucket == AssetClass.Gold ? SavingsKind.Gold : SavingsKind.Funds;
        var place = SavingsPlaces.Of(body.Bucket);
        var account = (await work.Savings.GetActiveAsync(userId, cancellationToken)).FirstOrDefault(a => a.Kind == kind && a.Place == place);
        if (account is null) work.Savings.Add(account = SavingsAccount.Create(userId, kind, 0, place, null, isMoneyMarket: body.Bucket == AssetClass.Fi, now));

        account.Change(body.Amount, now);
        var holding = Holding.Create(userId, body.Bucket, body.Amount, body.On, account, now);
        work.Assistant.Add(holding);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(holding.Id), Messages.Saved);
    }
}
