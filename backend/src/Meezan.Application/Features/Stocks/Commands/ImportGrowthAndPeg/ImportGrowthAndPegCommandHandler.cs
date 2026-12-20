using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.ImportGrowthAndPeg;

public sealed class ImportGrowthAndPegCommandHandler
    : IRequestHandler<ImportGrowthAndPegCommand, ApiResponse<GrowthPegImportResultDto>>
{
    private readonly IStockAdminService _stockAdminService;

    public ImportGrowthAndPegCommandHandler(IStockAdminService stockAdminService)
    {
        _stockAdminService = stockAdminService;
    }

    public async Task<ApiResponse<GrowthPegImportResultDto>> Handle(
        ImportGrowthAndPegCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _stockAdminService.ImportGrowthAndPegAsync(request.Rows, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<GrowthPegImportResultDto>.Success(res.Value)
            : ApiResponse<GrowthPegImportResultDto>.Failure(res.Error.Message, res.Error.Type);
    }
}
