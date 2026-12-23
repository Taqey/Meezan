using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Assistant.Queries.GetBucketFunds;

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
