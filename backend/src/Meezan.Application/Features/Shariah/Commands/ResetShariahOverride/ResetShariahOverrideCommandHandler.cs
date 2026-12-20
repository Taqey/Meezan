using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.ResetShariahOverride;

public sealed class ResetShariahOverrideCommandHandler
    : IRequestHandler<ResetShariahOverrideCommand, ApiResponse<ShariahOverridesDto>>
{
    private readonly IShariahAdminService _service;

    public ResetShariahOverrideCommandHandler(IShariahAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<ShariahOverridesDto>> Handle(
        ResetShariahOverrideCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _service.ResetOverrideAsync(request.Ticker, request.FieldName, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<ShariahOverridesDto>.Success(res.Value)
            : ApiResponse<ShariahOverridesDto>.Failure(res.Error.Message, res.Error.Type);
    }
}
