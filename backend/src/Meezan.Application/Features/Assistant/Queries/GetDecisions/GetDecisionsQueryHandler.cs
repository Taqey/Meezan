using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Assistant.Queries.GetDecisions;

public sealed class GetDecisionsQueryHandler(IAssistantReadService assistant, ICurrentUser currentUser) : IRequestHandler<GetDecisionsQuery, ApiResponse<IReadOnlyList<SavedDecisionDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SavedDecisionDto>>> Handle(GetDecisionsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SavedDecisionDto>>.Success(await assistant.GetDecisionsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
