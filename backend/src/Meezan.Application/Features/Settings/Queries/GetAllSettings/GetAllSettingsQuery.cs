using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Queries.GetAllSettings;

public sealed record GetAllSettingsQuery : IRequest<ApiResponse<PaginationDto<SystemSettingDto>>>;
