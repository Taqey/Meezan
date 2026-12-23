using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Market.ReadServices;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Assistant.Queries.GetPlan;

public sealed class GetPlanQueryHandler(IMoneyReadService money, IAssistantReadService assistant, IAssumptionReadService assumptions, IFundReadService funds, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetPlanQuery, ApiResponse<InvestmentPlanDto>>
{
    public async Task<ApiResponse<InvestmentPlanDto>> Handle(GetPlanQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var facts = await assistant.GetPlanFactsAsync(userId, cancellationToken);
        var picture = MoneyPicture.From(await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken));
        if (PlanBuilder.Build(picture, facts, await assumptions.GetAsync(cancellationToken)) is not { } plan) return ApiResponse<InvestmentPlanDto>.NotFound(Messages.AnswerFirst);

        return ApiResponse<InvestmentPlanDto>.Success(PlanBuilder.ToDto(plan, facts, await funds.GetAllAsync(cancellationToken)), Messages.Done);
    }
}
