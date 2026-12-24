using MediatR;
using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Funds.Commands.ReleaseFunds;

public sealed class ReleaseFundsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<ReleaseFundsCommand, ApiResponse<ChangedCountDto>>
{
    public async Task<ApiResponse<ChangedCountDto>> Handle(ReleaseFundsCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        var funds = await work.Funds.GetByCodesAsync(request.Codes, cancellationToken);
        var released = funds.Where(f => f.Category is { Origin: AssignmentOrigin.Manual }).ToList();
        foreach (var fund in released) (fund.Category!.Origin, fund.Category.AssignedBy, fund.Category.AssignedAt) = (AssignmentOrigin.Auto, null, now);

        if (released.Count > 0) work.RecordChange(currentUser, now, AuditEntities.FundCategoryFunds, "auto", null, new { Released = released.Select(f => f.Code) }, CacheTags.Funds);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<ChangedCountDto>.Success(new(released.Count, [.. request.Codes.Except(funds.Select(f => f.Code), StringComparer.OrdinalIgnoreCase)]), Messages.Saved);
    }
}
