using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Money.Commands.DeleteSavings;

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
