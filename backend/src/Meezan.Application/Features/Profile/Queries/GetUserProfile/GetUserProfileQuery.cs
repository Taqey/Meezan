using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Queries.GetUserProfile;

public sealed record GetUserProfileQuery() : IRequest<ApiResponse<UserProfileDto>>;
