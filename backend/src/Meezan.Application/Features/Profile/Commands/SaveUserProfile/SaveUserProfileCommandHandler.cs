using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Profile.Dtos;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Profile.Commands.SaveUserProfile;

public sealed class SaveUserProfileCommandHandler
    : IRequestHandler<SaveUserProfileCommand, ApiResponse<SavedProfileDto>>
{
    private readonly IUserProfileRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public SaveUserProfileCommandHandler(
        IUserProfileRepository repo,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<SavedProfileDto>> Handle(
        SaveUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<SavedProfileDto>.Failure("Unauthorized:User is not authenticated.");

        var profile = await _repo.GetProfileByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = new UserFinancialProfile
            {
                UserId = userId,
                ProfileJson = request.ProfileJson ?? "{}",
                FavoritesJson = request.FavoritesJson ?? "[]",
                CompletedLessonsJson = request.CompletedLessonsJson ?? "[]",
                UpdatedAtUtc = DateTime.UtcNow
            };
            _repo.AddProfile(profile);
        }
        else
        {
            profile.UpdateSections(request.ProfileJson, request.FavoritesJson, request.CompletedLessonsJson);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse<SavedProfileDto>.Success(new SavedProfileDto(
            HasProfile: true,
            ProfileJson: profile.ProfileJson,
            FavoritesJson: profile.FavoritesJson,
            CompletedLessonsJson: profile.CompletedLessonsJson,
            UpdatedAtUtc: profile.UpdatedAtUtc));
    }
}
