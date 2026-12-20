using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundLogos;

public sealed class BackfillFundLogosCommandHandler : IRequestHandler<BackfillFundLogosCommand, ApiResponse<BackfillFundLogosResultDto>>
{
    private readonly IFundLogoBackfillService _syncService;

    public BackfillFundLogosCommandHandler(IFundLogoBackfillService syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<BackfillFundLogosResultDto>> Handle(BackfillFundLogosCommand request, CancellationToken cancellationToken)
    {
        var stored = await _syncService.BackfillLogosAsync(cancellationToken);
        return ApiResponse<BackfillFundLogosResultDto>.Success(new BackfillFundLogosResultDto(stored, $"Downloaded {stored} fund logo(s)."));
    }
}
