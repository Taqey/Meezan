using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Profile.Dtos;

namespace Meezan.Application.Features.Profile.Commands.SaveUserProfile;

public sealed record SaveUserProfileCommand(
    string? ProfileJson,
    string? FavoritesJson,
    string? CompletedLessonsJson) : IRequest<ApiResponse<SavedProfileDto>>;
