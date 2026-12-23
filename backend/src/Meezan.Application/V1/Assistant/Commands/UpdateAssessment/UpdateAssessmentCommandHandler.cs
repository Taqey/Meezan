using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Domain.Assistant;

namespace Meezan.Application.V1.Assistant.Commands.UpdateAssessment;

public sealed class UpdateAssessmentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateAssessmentCommand, ApiResponse<AssessmentDto>>
{
    public async Task<ApiResponse<AssessmentDto>> Handle(UpdateAssessmentCommand request, CancellationToken cancellationToken)
    {
        var (userId, now) = (currentUser.RequiredId(), time.UtcNow());
        var latest = await work.Assistant.GetLatestAssessmentAsync(userId, cancellationToken);
        var answers = Assessments.Read(latest?.Answers ?? "{}");
        foreach (var (key, value) in request.Answers) answers[key] = value;

        var assessment = latest;
        if (assessment is not { CompletedAt: null })
        {
            assessment = Assessment.Start(userId, (latest?.Version ?? 0) + 1, now);
            if (latest is not null) assessment.SetAmounts(latest.MonthlyAmount, latest.LumpSum, latest.Way, now);
            work.Assistant.Add(assessment);
        }

        assessment.SaveAnswers(Assessments.Write(answers), answers.Count == Assessments.Total, now);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<AssessmentDto>.Success(Assessments.ToDto(answers), Messages.Saved);
    }
}
