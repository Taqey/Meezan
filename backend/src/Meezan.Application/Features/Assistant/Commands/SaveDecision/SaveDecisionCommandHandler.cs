using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Assistant;
using System.Text.Json;

namespace Meezan.Application.Features.Assistant.Commands.SaveDecision;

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
