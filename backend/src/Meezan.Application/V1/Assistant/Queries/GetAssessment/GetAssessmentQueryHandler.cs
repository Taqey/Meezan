using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetAssessment;

public sealed class GetAssessmentQueryHandler(IAssistantReadService assistant, ICurrentUser currentUser) : IRequestHandler<GetAssessmentQuery, ApiResponse<AssessmentDto>>
{
    public async Task<ApiResponse<AssessmentDto>> Handle(GetAssessmentQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AssessmentDto>.Success(Assessments.ToDto(Assessments.Read((await assistant.GetPlanFactsAsync(currentUser.RequiredId(), cancellationToken)).Answers)), Messages.Done);
}
