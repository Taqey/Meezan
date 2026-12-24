using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.DataSources.Commands.DecideFoundFund;

public sealed class DecideFoundFundCommandHandler(IUnitOfWork work, IFoundFunds found, ICurrentUser user, TimeProvider time) : IRequestHandler<DecideFoundFundCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DecideFoundFundCommand request, CancellationToken cancellationToken)
    {
        var fund = (await found.GetAsync(cancellationToken)).FirstOrDefault(x => x.State != FoundFundState.Ours && x.Code.Equals(request.Code, StringComparison.OrdinalIgnoreCase));
        if (fund is null) return ApiResponse.NotFound(Messages.FundUnknown);
        if (request.SameAs is { } ours && await work.Funds.FindIdAsync(ours, cancellationToken) is null) return ApiResponse.NotFound(Messages.FundUnknown);

        var decided = fund with { State = request.SameAs is null ? FoundFundState.Ignored : FoundFundState.Same, OurCode = request.SameAs };
        work.Enqueue(new FundsFound([decided], time.UtcNow()));
        work.RecordChange(user, time.UtcNow(), AuditEntities.Fund, fund.Code, new { fund.State, fund.OurCode }, new { decided.State, decided.OurCode });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
