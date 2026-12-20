using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Queries.GetAllSettings;

public sealed class GetAllSettingsQueryHandler
    : IRequestHandler<GetAllSettingsQuery, ApiResponse<PaginationDto<SystemSettingDto>>>
{
    private readonly ISiteSettingsReadQuery _readQuery;

    public GetAllSettingsQueryHandler(ISiteSettingsReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<PaginationDto<SystemSettingDto>>> Handle(
        GetAllSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var items = (await _readQuery.GetAllAsync(cancellationToken)).ToList();
        return ApiResponse<PaginationDto<SystemSettingDto>>.Success(new PaginationDto<SystemSettingDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count > 0 ? 1 : 0,
            Items = items
        });
    }
}
