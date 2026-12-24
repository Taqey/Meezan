using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Domain.Entities.Assistant;

namespace Meezan.Application.Features.Assistant.Commands.UpdateAssessment;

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
