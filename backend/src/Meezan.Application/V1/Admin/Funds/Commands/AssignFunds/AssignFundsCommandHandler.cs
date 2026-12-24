using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Funds.Commands.AssignFunds;

public sealed class AssignFundsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AssignFundsCommand, ApiResponse<ChangedCountDto>>
{
    public async Task<ApiResponse<ChangedCountDto>> Handle(AssignFundsCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        if (await work.Funds.GetCategoryAsync(request.Slug, cancellationToken) is not { } category) return ApiResponse<ChangedCountDto>.NotFound(Messages.NotFound);

        var funds = await work.Funds.GetByCodesAsync(request.Codes, cancellationToken);
        foreach (var fund in funds)
        {
            fund.Category ??= new FundCategoryAssignment();
            (fund.Category.FundCategoryId, fund.Category.Origin, fund.Category.AssignedBy, fund.Category.AssignedAt) = (category.Id, AssignmentOrigin.Manual, currentUser.RequiredId(), now);
        }

        var codes = funds.Select(f => f.Code).ToList();
        work.RecordChange(currentUser, now, AuditEntities.FundCategoryFunds, category.Slug, null, new { Added = codes }, FundTags.For(codes));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<ChangedCountDto>.Success(new(codes.Count, [.. request.Codes.Except(codes, StringComparer.OrdinalIgnoreCase)]), Messages.Saved);
    }
}
