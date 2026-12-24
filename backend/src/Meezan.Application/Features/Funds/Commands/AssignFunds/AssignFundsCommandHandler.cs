using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Application.Features.Funds.Commands.AssignFunds;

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
