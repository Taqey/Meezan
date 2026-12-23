using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Shariah.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Commands.RecomputeVerdicts;

public sealed class RecomputeVerdictsCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<RecomputeVerdictsCommand, ApiResponse<RecomputeDto>>
{
    public async Task<ApiResponse<RecomputeDto>> Handle(RecomputeVerdictsCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        var book = await ShariahBook.OpenAsync(work, now, cancellationToken);
        var changed = book.Stocks.Where(book.Revise).Select(x => x.Ticker).ToList();
        if (changed.Count > 0)
        {
            await VerdictAlerts.StampAsync(work, book.WithNewState, now, cancellationToken);
            work.RecordChange(user, now, AuditEntities.ShariahVerdict, "recompute", null, new { changed }, MarketTags.ForShariah(changed));
            await work.SaveChangesAsync(cancellationToken);
        }

        return ApiResponse<RecomputeDto>.Success(new(book.Stocks.Count, changed.Count), Messages.Saved);
    }
}
