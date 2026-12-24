using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Funds.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.DeleteFundCategory;

public sealed class DeleteFundCategoryCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeleteFundCategoryCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteFundCategoryCommand request, CancellationToken cancellationToken)
    {
        var all = await work.Funds.GetCategoriesAsync(cancellationToken);
        if (all.FirstOrDefault(c => c.Slug == request.Slug) is not { } category) return ApiResponse.NotFound(Messages.NotFound);

        var target = all.FirstOrDefault(c => c.Slug == request.MoveTo);
        if (request.MoveTo is not null && target is null) return ApiResponse.NotFound(Messages.NotFound);
        if (target is not null && CategoryTree.IsInside(target, category, all)) return ApiResponse.Failure(Messages.CategoryParentRule);

        var (children, funds) = (all.Where(c => c.ParentId == category.Id).ToList(), await work.Funds.GetByCategoryAsync(category.Id, cancellationToken));
        if (target is null && children.Count + funds.Count > 0) return ApiResponse.Conflict(Messages.CategoryNotEmpty);

        foreach (var child in children) child.ParentId = target!.Id;
        foreach (var fund in funds) fund.Category!.FundCategoryId = target!.Id;
        work.Funds.Remove(category);
        var before = new { category.NameAr, category.NameEn, Funds = funds.Select(f => f.Code), Children = children.Select(c => c.Slug) };
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.FundCategory, category.Slug, before, new { request.MoveTo }, FundTags.For(funds.Select(f => f.Code)));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
