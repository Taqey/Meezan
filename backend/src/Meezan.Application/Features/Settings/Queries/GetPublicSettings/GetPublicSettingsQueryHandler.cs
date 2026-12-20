using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Queries.GetPublicSettings;

public sealed class GetPublicSettingsQueryHandler
    : IRequestHandler<GetPublicSettingsQuery, ApiResponse<Dictionary<string, string>>>
{
    private readonly ISiteSettingsReadQuery _readQuery;

    public GetPublicSettingsQueryHandler(ISiteSettingsReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<Dictionary<string, string>>> Handle(
        GetPublicSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var settings = await _readQuery.GetPublicSettingsAsync(cancellationToken);
        return ApiResponse<Dictionary<string, string>>.Success(settings);
    }
}
