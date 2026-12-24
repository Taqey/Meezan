using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Funds.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFundCategory;

public sealed class UpdateFundCategoryCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateFundCategoryCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateFundCategoryCommand request, CancellationToken cancellationToken)
    {
        var (body, all) = (request.Body, await work.Funds.GetCategoriesAsync(cancellationToken));
        if (all.FirstOrDefault(c => c.Slug == request.Slug) is not { } category) return ApiResponse.NotFound(Messages.NotFound);

        var parent = all.FirstOrDefault(c => c.Slug == body.Parent);
        if (body.Parent is not null && parent is null) return ApiResponse.NotFound(Messages.NotFound);
        if (parent is not null && CategoryTree.IsInside(parent, category, all)) return ApiResponse.Failure(Messages.CategoryParentRule);

        var before = new { category.NameAr, category.NameEn, category.SortOrder, category.NoteAr, category.NoteEn, Parent = all.FirstOrDefault(c => c.Id == category.ParentId)?.Slug };
        (category.NameAr, category.NameEn, category.NoteAr, category.NoteEn) = (body.NameAr.Trim(), body.NameEn.Trim(), body.NoteAr, body.NoteEn);
        (category.SortOrder, category.ParentId) = ((short)body.SortOrder, parent?.Id);
        var codes = (await work.Funds.GetByCategoryAsync(category.Id, cancellationToken)).Select(f => f.Code);
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.FundCategory, category.Slug, before, body, FundTags.For(codes));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
