using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariahOpinions;

public sealed class GetAdminShariahOpinionsQueryHandler
    : IRequestHandler<GetAdminShariahOpinionsQuery, ApiResponse<AdminShariahOpinionsResponse>>
{
    private readonly IShariahAdminService _service;

    public GetAdminShariahOpinionsQueryHandler(IShariahAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<AdminShariahOpinionsResponse>> Handle(
        GetAdminShariahOpinionsQuery request,
        CancellationToken cancellationToken)
    {
        var res = await _service.GetOpinionsAsync(request.Ticker, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<AdminShariahOpinionsResponse>.Success(res.Value)
            : ApiResponse<AdminShariahOpinionsResponse>.Failure(res.Error.Message, res.Error.Type);
    }
}
