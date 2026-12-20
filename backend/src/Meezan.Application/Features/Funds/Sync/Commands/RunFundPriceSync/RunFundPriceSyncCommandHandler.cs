using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.RunFundPriceSync;

public sealed class RunFundPriceSyncCommandHandler : IRequestHandler<RunFundPriceSyncCommand, ApiResponse<FundPriceSyncResultDto>>
{
    private readonly IFundPriceSyncService _syncService;

    public RunFundPriceSyncCommandHandler(IFundPriceSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<FundPriceSyncResultDto>> Handle(RunFundPriceSyncCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _syncService.RunPriceSyncAsync(request.TriggeredBy, cancellationToken);
            return ApiResponse<FundPriceSyncResultDto>.Success(result);
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<FundPriceSyncResultDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }
}
