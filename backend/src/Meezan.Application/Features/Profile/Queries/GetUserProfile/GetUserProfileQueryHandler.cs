using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Queries.GetUserProfile;

public sealed class GetUserProfileQueryHandler
    : IRequestHandler<GetUserProfileQuery, ApiResponse<UserProfileDto>>
{
    private readonly IUserProfileReadQuery _readQuery;
    private readonly ICurrentUser _currentUser;

    public GetUserProfileQueryHandler(IUserProfileReadQuery readQuery, ICurrentUser currentUser)
    {
        _readQuery = readQuery;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<UserProfileDto>> Handle(
        GetUserProfileQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<UserProfileDto>.Failure("Unauthorized:User is not authenticated.");

        var profile = await _readQuery.GetProfileAsync(userId, cancellationToken);
        return ApiResponse<UserProfileDto>.Success(profile);
    }
}
