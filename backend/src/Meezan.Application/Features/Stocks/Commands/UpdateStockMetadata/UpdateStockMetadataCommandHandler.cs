using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockMetadata;

public sealed class UpdateStockMetadataCommandHandler
    : IRequestHandler<UpdateStockMetadataCommand, ApiResponse<UpdatedStockMetadataResult>>
{
    private readonly IStockAdminService _stockAdminService;

    public UpdateStockMetadataCommandHandler(IStockAdminService stockAdminService)
    {
        _stockAdminService = stockAdminService;
    }

    public async Task<ApiResponse<UpdatedStockMetadataResult>> Handle(
        UpdateStockMetadataCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _stockAdminService.UpdateStockMetadataAsync(request.StockId, request.Request, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<UpdatedStockMetadataResult>.Success(res.Value)
            : ApiResponse<UpdatedStockMetadataResult>.Failure(res.Error.Message, res.Error.Type);
    }
}
