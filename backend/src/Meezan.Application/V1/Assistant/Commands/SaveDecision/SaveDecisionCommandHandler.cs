using System.Text.Json;
using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Domain.Assistant;

namespace Meezan.Application.V1.Assistant.Commands.SaveDecision;

public sealed class SaveDecisionCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<SaveDecisionCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(SaveDecisionCommand request, CancellationToken cancellationToken)
    {
        var decision = SavedDecision.Create(currentUser.RequiredId(), request.Body.Tool, JsonSerializer.Serialize(request.Body.Inputs), time.UtcNow());
        work.Assistant.Add(decision);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(decision.Id), Messages.Saved);
    }
}
