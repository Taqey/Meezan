using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.UpsertAdminShariahOpinion;

public sealed class UpsertAdminShariahOpinionCommandHandler
    : IRequestHandler<UpsertAdminShariahOpinionCommand, ApiResponse<AdminShariahOpinionItem>>
{
    private readonly IShariahAdminService _service;

    public UpsertAdminShariahOpinionCommandHandler(IShariahAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<AdminShariahOpinionItem>> Handle(
        UpsertAdminShariahOpinionCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _service.UpsertOpinionAsync(
            request.Ticker,
            request.SourceKey,
            request.Status,
            request.Percentage,
            request.Note,
            cancellationToken);
        return res.IsSuccess
            ? ApiResponse<AdminShariahOpinionItem>.Success(res.Value)
            : ApiResponse<AdminShariahOpinionItem>.Failure(res.Error.Message, res.Error.Type);
    }
}
