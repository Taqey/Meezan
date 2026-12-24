using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Funds.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFund;

public sealed class UpdateFundCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateFundCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateFundCommand request, CancellationToken cancellationToken)
    {
        if (await work.Funds.GetAsync(request.Code, cancellationToken) is not { } fund) return ApiResponse.NotFound(Messages.FundUnknown);

        var body = request.Body;
        var index = body.TracksIndex is null ? null : await work.Indices.GetAsync(body.TracksIndex, cancellationToken);
        if (body.TracksIndex is not null && index is null) return ApiResponse.Failure(Messages.FundBodyRule);

        var before = FundEdits.Snapshot(fund);
        FundEdits.Apply(fund, body, index?.Id);
        work.Enqueue(new FundDescriptionChanged(fund.Code, body.DescriptionAr, body.DescriptionEn));
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.Fund, fund.Code, before, FundEdits.Snapshot(fund), FundTags.For([fund.Code]));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
