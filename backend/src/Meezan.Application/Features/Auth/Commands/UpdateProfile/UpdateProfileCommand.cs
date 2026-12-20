using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.UpdateProfile;

public sealed record UpdateProfileCommand(
    string? FullName,
    string? Email,
    string? PhoneNumber) : IRequest<ApiResponse<AuthUserProfileDto>>;
