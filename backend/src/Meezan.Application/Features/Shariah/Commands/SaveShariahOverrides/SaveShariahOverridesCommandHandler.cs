using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.SaveShariahOverrides;

public sealed class SaveShariahOverridesCommandHandler
    : IRequestHandler<SaveShariahOverridesCommand, ApiResponse<ShariahOverridesDto>>
{
    private readonly IShariahAdminService _service;

    public SaveShariahOverridesCommandHandler(IShariahAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<ShariahOverridesDto>> Handle(
        SaveShariahOverridesCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _service.SaveOverridesAsync(request.Ticker, request.Request, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<ShariahOverridesDto>.Success(res.Value)
            : ApiResponse<ShariahOverridesDto>.Failure(res.Error.Message, res.Error.Type);
    }
}
