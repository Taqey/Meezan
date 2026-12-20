using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Commands.DeleteHolding;

public sealed class DeleteHoldingCommandHandler : IRequestHandler<DeleteHoldingCommand, ApiResponse>
{
    private readonly IUserProfileRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public DeleteHoldingCommandHandler(
        IUserProfileRepository repo,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse> Handle(
        DeleteHoldingCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse.Failure("Unauthorized:User is not authenticated.");

        var item = await _repo.GetHoldingByIdAndUserAsync(request.Id, userId, cancellationToken);
        if (item is null)
            return ApiResponse.Failure("Holding not found.");

        _repo.RemoveHolding(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success("Holding deleted.");
    }
}
