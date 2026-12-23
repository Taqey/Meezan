using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Indices.Commands.SetMember;

public sealed class SetIndexMemberCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<SetIndexMemberCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SetIndexMemberCommand request, CancellationToken cancellationToken)
    {
        if (await work.Indices.GetWithConstituentsAsync(request.Code, cancellationToken) is not { } index) return ApiResponse.NotFound(AdminMessages.IndexUnknown);
        if (await work.Stocks.FindIdAsync(request.Ticker, cancellationToken) is not { } stockId) return ApiResponse.NotFound(AdminMessages.StockUnknown);

        var member = index.Constituents.Find(x => x.StockId == stockId);
        var before = member is null ? null : new { member.WeightPct };
        if (member is null) index.Constituents.Add(member = new IndexConstituent { StockId = stockId });
        member.WeightPct = request.WeightPct;
        work.RecordChange(user, time.UtcNow(), AuditEntities.IndexMembers, $"{index.Code}:{request.Ticker}", before, new { request.WeightPct }, MarketTags.ForStocks([request.Ticker]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
