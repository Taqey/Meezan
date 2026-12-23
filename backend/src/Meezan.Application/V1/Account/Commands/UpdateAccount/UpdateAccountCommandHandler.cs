using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Account.Commands.UpdateAccount;

/// <summary>A new kind of income has no amount yet, so the money setup asks about it again.</summary>
public sealed class UpdateAccountCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateAccountCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        if (await work.Accounts.GetDetailsAsync(userId, cancellationToken) is not { } details) return ApiResponse.Unauthorized(Messages.SessionExpired);

        details.Update(body.FirstName, body.LastName, body.BirthYear, body.Gender, body.Dependants, body.HasSecondIncome, now);
        var sources = await work.Money.GetIncomeSourcesAsync(userId, cancellationToken);
        foreach (var source in sources.Where(s => !body.IncomeKinds.Contains(s.Kind))) work.Money.Remove(source);
        foreach (var kind in body.IncomeKinds.Where(k => sources.All(s => s.Kind != k))) work.Money.Add(IncomeSource.Create(userId, kind, now));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
