using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Indices.Common.Helpers;

namespace Meezan.Application.Features.Indices.Commands.ImportIndexMembers;

public sealed class ImportIndexMembersCommandHandler(IUnitOfWork work, IIndexFileReader files, ICurrentUser user, TimeProvider time) : IRequestHandler<ImportIndexMembersCommand, ApiResponse<IndexImportDto>>
{
    public async Task<ApiResponse<IndexImportDto>> Handle(ImportIndexMembersCommand request, CancellationToken cancellationToken)
    {
        if (await work.Indices.GetWithConstituentsAsync(request.Code, cancellationToken) is not { } index) return ApiResponse<IndexImportDto>.NotFound(AdminMessages.IndexUnknown);
        if (await files.ReadAsync(request.File, request.FileName, cancellationToken) is not { } rows) return ApiResponse<IndexImportDto>.Failure(AdminMessages.FileUnreadable);
        if (rows.Count == 0) return ApiResponse<IndexImportDto>.Failure(AdminMessages.FileEmpty);

        var match = IndexFileMatch.Match(rows, await work.Stocks.GetEveryAsync(cancellationToken), await work.Sectors.GetAllAsync(cancellationToken));
        if (match.Members.Count == 0) return ApiResponse<IndexImportDto>.Failure(AdminMessages.FileEmpty);

        foreach (var stock in match.NewStocks) work.Stocks.Add(stock);
        await work.SaveChangesAsync(cancellationToken);
        var result = IndexMembership.Replace(index, match);
        work.RecordChange(user, time.UtcNow(), AuditEntities.IndexMembers, index.Code, null, new { request.FileName, result }, MarketTags.ForStocks(match.Members.Select(x => x.Stock.Ticker)));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IndexImportDto>.Success(result, Messages.Saved);
    }
}
