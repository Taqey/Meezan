using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Savings.Commands.SetEmergency;

public sealed class SetEmergencyCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<SetEmergencyCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SetEmergencyCommand request, CancellationToken cancellationToken)
    {
        var now = time.UtcNow();
        (await work.Savings.GetEmergencyAccountAsync(currentUser.RequiredId(), now, cancellationToken)).Set(request.Amount, now);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
