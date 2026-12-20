using MediatR;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.DTOs;

namespace Meezan.Application.Features.Shariah.Queries.GetSourcePdfsStatus;

public sealed class GetSourcePdfsStatusQueryHandler : IRequestHandler<GetSourcePdfsStatusQuery, ApiResponse<List<SourcePdfStatusDto>>>
{
    private readonly IShariahSourcePdfStorage _storage;

    public GetSourcePdfsStatusQueryHandler(IShariahSourcePdfStorage storage)
    {
        _storage = storage;
    }

    public async Task<ApiResponse<List<SourcePdfStatusDto>>> Handle(GetSourcePdfsStatusQuery request, CancellationToken cancellationToken)
    {
        var items = await _storage.GetSourcePdfsStatusAsync(cancellationToken);
        return ApiResponse<List<SourcePdfStatusDto>>.Success(items);
    }
}
