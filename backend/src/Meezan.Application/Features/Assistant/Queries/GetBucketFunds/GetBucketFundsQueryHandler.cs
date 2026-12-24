using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Helpers;

namespace Meezan.Application.Features.Assistant.Queries.GetBucketFunds;

public sealed class GetBucketFundsQueryHandler(IAssistantReadService assistant, IFundReadService funds, ICurrentUser currentUser) : IRequestHandler<GetBucketFundsQuery, ApiResponse<IReadOnlyList<FundPickDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FundPickDto>>> Handle(GetBucketFundsQuery request, CancellationToken cancellationToken)
    {
        if (FundPicks.BucketOf(request.Bucket) is not { } bucket) return ApiResponse<IReadOnlyList<FundPickDto>>.NotFound(Messages.NotFound);

        var facts = await assistant.GetPlanFactsAsync(currentUser.RequiredId(), cancellationToken);
        var shariahOnly = Assessments.Read(facts.Answers).TryGetValue("sh", out var universe) && universe.ToString() == "sh";
        return ApiResponse<IReadOnlyList<FundPickDto>>.Success([.. FundPicks.For(bucket, shariahOnly, await funds.GetAllAsync(cancellationToken)).Select(f => f.ToPick())], Messages.Done);
    }
}
