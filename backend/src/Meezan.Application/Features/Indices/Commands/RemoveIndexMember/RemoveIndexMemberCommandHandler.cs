using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Indices.Commands.RemoveIndexMember;

public sealed class RemoveIndexMemberCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<RemoveIndexMemberCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(RemoveIndexMemberCommand request, CancellationToken cancellationToken)
    {
        if (await work.Indices.GetWithConstituentsAsync(request.Code, cancellationToken) is not { } index) return ApiResponse.NotFound(AdminMessages.IndexUnknown);
        var stockId = await work.Stocks.FindIdAsync(request.Ticker, cancellationToken);
        if (index.Constituents.Find(x => x.StockId == stockId) is not { } member) return ApiResponse.NotFound(AdminMessages.NotMember);

        index.Constituents.Remove(member);
        work.RecordChange(user, time.UtcNow(), AuditEntities.IndexMembers, $"{index.Code}:{request.Ticker}", new { member.WeightPct }, null, MarketTags.ForStocks([request.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
