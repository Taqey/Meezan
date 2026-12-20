using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Commands.UpdateHolding;

public sealed class UpdateHoldingCommandHandler
    : IRequestHandler<UpdateHoldingCommand, ApiResponse<UserHoldingDto>>
{
    private readonly IUserProfileRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public UpdateHoldingCommandHandler(
        IUserProfileRepository repo,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<UserHoldingDto>> Handle(
        UpdateHoldingCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<UserHoldingDto>.Failure("Unauthorized:User is not authenticated.");

        var item = await _repo.GetHoldingByIdAndUserAsync(request.Id, userId, cancellationToken);
        if (item is null)
            return ApiResponse<UserHoldingDto>.Failure("NotFound:Holding not found.");

        if (string.IsNullOrWhiteSpace(request.AssetName) || request.CurrentValueEgp < 0)
            return ApiResponse<UserHoldingDto>.Failure("Validation:بيانات الأصل غير صالحة.");

        item.UpdatePosition(
            string.IsNullOrWhiteSpace(request.Bucket) ? item.Bucket : request.Bucket,
            request.AssetName,
            request.CurrentValueEgp,
            request.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse<UserHoldingDto>.Success(new UserHoldingDto(
            item.Id,
            item.UserId,
            item.Bucket,
            item.AssetName,
            item.CurrentValueEgp,
            item.Notes,
            item.UpdatedAtUtc));
    }
}
