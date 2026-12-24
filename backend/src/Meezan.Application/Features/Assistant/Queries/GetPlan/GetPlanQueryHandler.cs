using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetPlan;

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
