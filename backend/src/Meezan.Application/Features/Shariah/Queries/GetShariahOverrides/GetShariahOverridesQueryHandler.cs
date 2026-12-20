using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Queries.GetShariahOverrides;

public sealed class GetShariahOverridesQueryHandler
    : IRequestHandler<GetShariahOverridesQuery, ApiResponse<ShariahOverridesDto>>
{
    private readonly IShariahAdminService _service;

    public GetShariahOverridesQueryHandler(IShariahAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<ShariahOverridesDto>> Handle(
        GetShariahOverridesQuery request,
        CancellationToken cancellationToken)
    {
        var res = await _service.GetOverridesAsync(request.Ticker, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<ShariahOverridesDto>.Success(res.Value)
            : ApiResponse<ShariahOverridesDto>.Failure(res.Error.Message, res.Error.Type);
    }
}
