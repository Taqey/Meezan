using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;

public sealed class BackfillFundPriceHistoryCommandHandler
    : IRequestHandler<BackfillFundPriceHistoryCommand, ApiResponse<FundPriceHistoryBackfillResultDto>>
{
    private readonly IFundPriceSyncService _syncService;

    public BackfillFundPriceHistoryCommandHandler(IFundPriceSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<FundPriceHistoryBackfillResultDto>> Handle(
        BackfillFundPriceHistoryCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _syncService.BackfillPriceHistoryAsync(request.DryRun, request.SpecificFundId, cancellationToken);
            return ApiResponse<FundPriceHistoryBackfillResultDto>.Success(result);
        }
        catch (Exception ex)
        {
            return ApiResponse<FundPriceHistoryBackfillResultDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }
}