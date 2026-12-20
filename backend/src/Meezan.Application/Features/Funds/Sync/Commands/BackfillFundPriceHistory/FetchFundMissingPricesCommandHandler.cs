using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;

public sealed class FetchFundMissingPricesCommandHandler
    : IRequestHandler<FetchFundMissingPricesCommand, ApiResponse<FetchFundMissingPricesResultDto>>
{
    private readonly IFundPriceSyncService _syncService;

    public FetchFundMissingPricesCommandHandler(IFundPriceSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<FetchFundMissingPricesResultDto>> Handle(
        FetchFundMissingPricesCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _syncService.FetchMissingPricesForFundAsync(
                request.FundId,
                request.TriggeredBy,
                request.BypassCooldown,
                cancellationToken);

            if (result.AlreadyRunning)
            {
                return ApiResponse<FetchFundMissingPricesResultDto>.Conflict(result.Message);
            }

            if (result.OnCooldown)
            {
                return ApiResponse<FetchFundMissingPricesResultDto>.Conflict(result.Message);
            }

            return ApiResponse<FetchFundMissingPricesResultDto>.Success(result);
        }
        catch (KeyNotFoundException ex)
        {
            return ApiResponse<FetchFundMissingPricesResultDto>.NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return ApiResponse<FetchFundMissingPricesResultDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }
}
