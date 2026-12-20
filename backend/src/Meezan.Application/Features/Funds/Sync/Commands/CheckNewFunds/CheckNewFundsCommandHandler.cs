using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.CheckNewFunds;

public sealed class CheckNewFundsCommandHandler : IRequestHandler<CheckNewFundsCommand, CheckNewFundsResultDto>
{
    private readonly IFundCatalogSyncService _syncService;

    public CheckNewFundsCommandHandler(IFundCatalogSyncService syncService)
    {
        _syncService = syncService;
    }

    public Task<CheckNewFundsResultDto> Handle(CheckNewFundsCommand request, CancellationToken cancellationToken)
        => _syncService.CheckNewFundsAsync(request.TriggeredBy, cancellationToken);
}
