using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Services.Assistant;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetAssistant;

public sealed class GetAssistantQueryHandler(IMoneyReadService money, IAssistantReadService assistant, IAssumptionReadService assumptions, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetAssistantQuery, ApiResponse<AssistantDto>>
{
    public async Task<ApiResponse<AssistantDto>> Handle(GetAssistantQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var picture = MoneyPicture.From(await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken));
        var facts = await assistant.GetPlanFactsAsync(userId, cancellationToken);
        var plan = PlanBuilder.Build(picture, facts, await assumptions.GetAsync(cancellationToken));
        var path = AssistantPath.Build(new(
            picture.IsReady, picture.Usual.Surplus, picture.Facts.EmergencyFund, picture.Emergency.Target, picture.Commitments.Count(c => !c.IsFinished), picture.MonthlyReserve,
            picture.TopDebt?.YearlyRate ?? 0, picture.Tasks(CommitmentNames.Of).All(t => t.IsDone), picture.IsEmergencyDone, Assessments.Read(facts.Answers).Count, Assessments.Total, plan?.Band));
        return ApiResponse<AssistantDto>.Success(new(
            picture.NextStep(CommitmentNames.Of).ToDto(),
            [.. path.Select(p => new PathItemDto(p.Code, p.State, p.Amount, p.Target, p.HasHighDebt, p.Band, p.Started, p.IsMonthDone))],
            picture.SavingsTotal), Messages.Done);
    }
}
