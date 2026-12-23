using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Assistant.Queries.GetDecisions;

public sealed class GetDecisionsQueryHandler(IAssistantReadService assistant, ICurrentUser currentUser) : IRequestHandler<GetDecisionsQuery, ApiResponse<IReadOnlyList<SavedDecisionDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SavedDecisionDto>>> Handle(GetDecisionsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SavedDecisionDto>>.Success(await assistant.GetDecisionsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
