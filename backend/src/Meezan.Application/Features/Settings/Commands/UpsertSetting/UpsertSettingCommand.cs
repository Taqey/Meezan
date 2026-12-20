using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Settings.Commands.UpsertSetting;

public sealed record UpsertSettingCommand(
    string? Key,
    string? Value,
    string? Description) : IRequest<ApiResponse<SystemSetting>>;
