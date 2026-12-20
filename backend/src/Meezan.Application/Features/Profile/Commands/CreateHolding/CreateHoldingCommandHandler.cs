using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Profile.Commands.CreateHolding;

public sealed class CreateHoldingCommandHandler
    : IRequestHandler<CreateHoldingCommand, ApiResponse<UserHoldingDto>>
{
    private readonly IUserProfileRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CreateHoldingCommandHandler(
        IUserProfileRepository repo,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<UserHoldingDto>> Handle(
        CreateHoldingCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<UserHoldingDto>.Failure("Unauthorized:User is not authenticated.");

        if (string.IsNullOrWhiteSpace(request.AssetName) || request.CurrentValueEgp < 0)
            return ApiResponse<UserHoldingDto>.Failure("بيانات الأصل غير صالحة.");

        var item = new UserPortfolioHolding { UserId = userId };
        item.UpdatePosition(request.Bucket, request.AssetName, request.CurrentValueEgp, request.Notes);

        _repo.AddHolding(item);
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
