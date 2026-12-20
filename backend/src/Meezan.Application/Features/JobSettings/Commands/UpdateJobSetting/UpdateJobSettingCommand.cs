using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.JobSettings.Commands.UpdateJobSetting;

public record UpdateJobSettingCommand(string JobKey, bool Enabled) : IRequest<ApiResponse<UpdateJobSettingResultDto>>;
