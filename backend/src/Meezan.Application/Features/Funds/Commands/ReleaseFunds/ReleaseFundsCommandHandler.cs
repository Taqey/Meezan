using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Application.Features.Funds.Commands.ReleaseFunds;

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
