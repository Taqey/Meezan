using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddSavings;

public sealed class AddSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddSavingsCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(AddSavingsCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var account = SavingsAccount.Create(currentUser.RequiredId(), body.Kind, body.Amount, body.Place, body.MaturesOn, body.Place == SavingsPlaces.MoneyMarket, time.UtcNow());
        work.Savings.Add(account);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(account.Id), Messages.Saved);
    }
}
