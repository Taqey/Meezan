using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Sync.Commands.UpdateFundSyncSettings;

public sealed class UpdateFundSyncSettingsCommandHandler : IRequestHandler<UpdateFundSyncSettingsCommand, ApiResponse<FundSyncSettings>>
{
    private readonly IFundSyncSettingsRepository _syncSettingsRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFundSyncSettingsCommandHandler(
        IFundSyncSettingsRepository syncSettingsRepo,
        IUnitOfWork unitOfWork)
    {
        _syncSettingsRepo = syncSettingsRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<FundSyncSettings>> Handle(UpdateFundSyncSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _syncSettingsRepo.GetAsync(cancellationToken);
        if (settings == null)
        {
            settings = new FundSyncSettings { Id = 1 };
        }

        settings.IsEnabled = request.IsEnabled ?? settings.IsEnabled;
        if (request.RunTimeCairo.HasValue) settings.RunTimeCairo = request.RunTimeCairo.Value;
        settings.PreventOverlap = request.PreventOverlap ?? settings.PreventOverlap;
        settings.RequestDelaySeconds = request.RequestDelaySeconds ?? settings.RequestDelaySeconds;
        settings.MaxRetries = request.MaxRetries ?? settings.MaxRetries;
        settings.RetryBackoffSeconds = request.RetryBackoffSeconds ?? settings.RetryBackoffSeconds;
        if (request.AutoIndexFundTypeEnabled.HasValue) settings.AutoIndexFundTypeEnabled = request.AutoIndexFundTypeEnabled.Value;
        if (request.AutoClassificationEnabled.HasValue) settings.AutoClassificationEnabled = request.AutoClassificationEnabled.Value;
        if (request.FullSyncScheduleEnabled.HasValue) settings.FullSyncScheduleEnabled = request.FullSyncScheduleEnabled.Value;
        if (request.FullSyncRunTimeCairo.HasValue) settings.FullSyncRunTimeCairo = request.FullSyncRunTimeCairo.Value;
        settings.UpdatedAt = DateTime.UtcNow;
        settings.UpdatedBy = "admin";

        _syncSettingsRepo.Update(settings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<FundSyncSettings>.Success(settings);
    }
}
