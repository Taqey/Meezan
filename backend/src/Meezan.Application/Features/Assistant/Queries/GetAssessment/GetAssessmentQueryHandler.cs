using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Application.Features.Assistant.Common.Helpers;

namespace Meezan.Application.Features.Assistant.Queries.GetAssessment;

public sealed class GetAssessmentQueryHandler(IAssistantReadService assistant, ICurrentUser currentUser) : IRequestHandler<GetAssessmentQuery, ApiResponse<AssessmentDto>>
{
    public async Task<ApiResponse<AssessmentDto>> Handle(GetAssessmentQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AssessmentDto>.Success(Assessments.ToDto(Assessments.Read((await assistant.GetPlanFactsAsync(currentUser.RequiredId(), cancellationToken)).Answers)), Messages.Done);
}
