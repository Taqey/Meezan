using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.JobSettings.Queries.GetJobSettings;

public class GetJobSettingsQueryHandler : IRequestHandler<GetJobSettingsQuery, ApiResponse<Dictionary<string, bool>>>
{
    private readonly IJobSettingRepository _repository;

    public GetJobSettingsQueryHandler(IJobSettingRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<Dictionary<string, bool>>> Handle(GetJobSettingsQuery request, CancellationToken cancellationToken)
    {
        var rows = await _repository.GetAllAsync(cancellationToken);
        return ApiResponse<Dictionary<string, bool>>.Success(rows.ToDictionary(s => s.JobKey, s => s.Enabled));
    }
}

