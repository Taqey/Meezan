using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Commands.DeleteSetting;

public sealed record DeleteSettingCommand(string Key) : IRequest<ApiResponse>;
