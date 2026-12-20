using MediatR;
using Meezan.Application.Common.Interfaces.Admin;

namespace Meezan.Application.Features.Stocks.Commands.SyncGrowthAndPeg;

public sealed class SyncGrowthAndPegCommandHandler
    : IRequestHandler<SyncGrowthAndPegCommand, GrowthPegSyncResultDto>
{
    private readonly IStockAdminService _stockAdminService;

    public SyncGrowthAndPegCommandHandler(IStockAdminService stockAdminService)
    {
        _stockAdminService = stockAdminService;
    }

    public Task<GrowthPegSyncResultDto> Handle(
        SyncGrowthAndPegCommand request,
        CancellationToken cancellationToken)
        => _stockAdminService.SyncGrowthAndPegFromSimplyWallStAsync(cancellationToken);
}
