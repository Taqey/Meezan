using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Queries.GetUserHoldings;

public sealed class GetUserHoldingsQueryHandler
    : IRequestHandler<GetUserHoldingsQuery, ApiResponse<PaginationDto<UserHoldingDto>>>
{
    private readonly IUserProfileReadQuery _readQuery;
    private readonly ICurrentUser _currentUser;

    public GetUserHoldingsQueryHandler(IUserProfileReadQuery readQuery, ICurrentUser currentUser)
    {
        _readQuery = readQuery;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<PaginationDto<UserHoldingDto>>> Handle(
        GetUserHoldingsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return ApiResponse<PaginationDto<UserHoldingDto>>.Failure("Unauthorized:User is not authenticated.");

        var items = (await _readQuery.GetHoldingsAsync(userId, cancellationToken)).ToList();
        return ApiResponse<PaginationDto<UserHoldingDto>>.Success(new PaginationDto<UserHoldingDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count > 0 ? 1 : 0,
            Items = items
        });
    }
}
