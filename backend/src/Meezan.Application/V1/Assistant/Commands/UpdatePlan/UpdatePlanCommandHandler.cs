using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Assistant.Commands.UpdatePlan;

public sealed class UpdatePlanCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdatePlanCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        if (await work.Assistant.GetLatestAssessmentAsync(currentUser.RequiredId(), cancellationToken) is not { CompletedAt: not null } assessment) return ApiResponse.NotFound(Messages.AnswerFirst);

        var body = request.Body;
        assessment.SetAmounts(body.Monthly ?? assessment.MonthlyAmount, body.LumpSum ?? assessment.LumpSum, body.Way ?? assessment.Way, time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
