using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Shariah.Common.Dtos;
using Meezan.Application.Features.Shariah.Common.Helpers;

namespace Meezan.Application.Features.Shariah.Commands.ImportOpinions;

public sealed class ImportOpinionsCommandHandler(IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<ImportOpinionsCommand, ApiResponse<ImportOpinionsDto>>
{
    public async Task<ApiResponse<ImportOpinionsDto>> Handle(ImportOpinionsCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        var book = await ShariahBook.OpenAsync(work, now, cancellationToken);
        var import = PublishedList.Apply(book, request.Source, request.Body, now);
        if (import.Result.Saved == 0) return ApiResponse<ImportOpinionsDto>.NotFound(AdminMessages.StocksUnknown);

        await VerdictAlerts.StampAsync(work, book.WithNewState, now, cancellationToken);
        work.RecordChange(user, now, AuditEntities.ShariahOpinion, request.Source, null, new { request.Body.ReportedOn, import.Result }, MarketTags.ForShariah(import.Touched));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<ImportOpinionsDto>.Success(import.Result, Messages.Saved);
    }
}
