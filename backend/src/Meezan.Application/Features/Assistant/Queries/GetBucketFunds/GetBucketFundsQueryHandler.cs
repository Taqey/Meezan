using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetBucketFunds;

public sealed class GetBucketFundsQueryHandler(IMoneyReadService money, IAssistantReadService assistant, IAssumptionReadService assumptions, IFundReadService funds, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetBucketFundsQuery, ApiResponse<IReadOnlyList<FundPickDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FundPickDto>>> Handle(GetBucketFundsQuery request, CancellationToken cancellationToken)
    {
        if (FundPicks.BucketOf(request.Bucket) is not { } bucket) return ApiResponse<IReadOnlyList<FundPickDto>>.NotFound(Messages.NotFound);

        var userId = currentUser.RequiredId();
        var facts = await assistant.GetPlanFactsAsync(userId, cancellationToken);
        var shariahOnly = Assessments.Read(facts.Answers).TryGetValue("sh", out var universe) && universe.ToString() == "sh";
        RiskBand? band = null;
        if (bucket == AssetClass.Sat)
        {
            var picture = MoneyPicture.From(await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken));
            band = PlanBuilder.Build(picture, facts, await assumptions.GetAsync(cancellationToken))?.Band;
        }

        return ApiResponse<IReadOnlyList<FundPickDto>>.Success([.. FundPicks.For(bucket, shariahOnly, await funds.GetAllAsync(cancellationToken), band).Select(f => f.ToPick())], Messages.Done);
    }
}
