using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Savings.Commands.DeleteSavings;

public sealed class DeleteSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeleteSavingsCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteSavingsCommand request, CancellationToken cancellationToken)
    {
        if (await work.Savings.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } account) return ApiResponse.NotFound(Messages.NotFound);

        account.Remove(time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
