using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Assistant.Rules;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Assistant.Queries.GetAssistant;

public sealed class GetAssistantQueryHandler(IMoneyReadService money, IAssistantReadService assistant, IAssumptionReadService assumptions, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetAssistantQuery, ApiResponse<AssistantDto>>
{
    public async Task<ApiResponse<AssistantDto>> Handle(GetAssistantQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var picture = MoneyPicture.From(await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken));
        var facts = await assistant.GetPlanFactsAsync(userId, cancellationToken);
        var plan = PlanBuilder.Build(picture, facts, await assumptions.GetAsync(cancellationToken));
        var path = AssistantPath.Build(new(
            picture.IsReady, picture.Usual.Surplus, picture.SavedForEmergency, picture.Emergency.Target, picture.Commitments.Count(c => !c.IsFinished), picture.MonthlyReserve,
            picture.TopDebt?.YearlyRate ?? 0, Assessments.Read(facts.Answers).Count, Assessments.Total, plan?.Band));
        return ApiResponse<AssistantDto>.Success(new(
            picture.NextStep(CommitmentNames.Of).ToDto(),
            [.. path.Select(p => new PathItemDto(p.Code, p.State, p.Amount, p.Target, p.HasHighDebt, p.Band, p.Started))],
            picture.SavingsTotal), Messages.Done);
    }
}
