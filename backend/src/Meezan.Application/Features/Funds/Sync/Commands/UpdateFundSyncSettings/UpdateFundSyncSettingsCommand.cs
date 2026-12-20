using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Sync.Commands.UpdateFundSyncSettings;

public sealed record UpdateFundSyncSettingsCommand : IRequest<ApiResponse<FundSyncSettings>>
{
    public bool? IsEnabled { get; init; }
    public TimeOnly? RunTimeCairo { get; init; }
    public bool? PreventOverlap { get; init; }
    public int? RequestDelaySeconds { get; init; }
    public int? MaxRetries { get; init; }
    public int? RetryBackoffSeconds { get; init; }
    public bool? AutoIndexFundTypeEnabled { get; init; }
    public bool? AutoClassificationEnabled { get; init; }
    public bool? FullSyncScheduleEnabled { get; init; }
    public TimeOnly? FullSyncRunTimeCairo { get; init; }
}
