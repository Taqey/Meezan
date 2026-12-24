using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.Funds.Commands.CreateFundCategory;

public sealed class CreateFundCategoryCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<CreateFundCategoryCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(CreateFundCategoryCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        if (await work.Funds.GetCategoryAsync(body.Slug, cancellationToken) is not null) return ApiResponse.Conflict(Messages.CategorySlugTaken);

        var parent = body.Parent is null ? null : await work.Funds.GetCategoryAsync(body.Parent, cancellationToken);
        if (body.Parent is not null && parent is null) return ApiResponse.NotFound(Messages.NotFound);

        work.Funds.Add(new FundCategory { Slug = body.Slug, NameAr = body.NameAr.Trim(), NameEn = body.NameEn.Trim(), NoteAr = body.NoteAr, NoteEn = body.NoteEn, SortOrder = (short)body.SortOrder, ParentId = parent?.Id });
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.FundCategory, body.Slug, null, body, CacheTags.Funds);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
