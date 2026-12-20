using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Sync.Commands.RunFundSync;

public sealed class RunFundSyncCommandHandler : IRequestHandler<RunFundSyncCommand, ApiResponse<FundSyncLog>>
{
    private readonly IFundCatalogSyncService _syncService;

    public RunFundSyncCommandHandler(IFundCatalogSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<FundSyncLog>> Handle(RunFundSyncCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return ApiResponse<FundSyncLog>.Success(await _syncService.RunSyncAsync(request.TriggeredBy, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<FundSyncLog>.Failure(ex.Message, ErrorType.Validation);
        }
    }
}
